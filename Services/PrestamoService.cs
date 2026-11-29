using System.Data;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class PrestamoService
{
    private readonly ApplicationDbContext _context;
private readonly NotificacionService _notificacionService;

public PrestamoService(
    ApplicationDbContext context,
    NotificacionService notificacionService)
{
    _context = context;
    _notificacionService = notificacionService;
}

    private static NotificacionDTO ConvertirNotificacionDTO(
    Notificacion notificacion)
{
    return new NotificacionDTO
    {
        Id = notificacion.Id,
        Titulo = notificacion.Titulo,
        Mensaje = notificacion.Mensaje,
        Tipo = notificacion.Tipo,
        Leida = notificacion.Leida,
        FechaCreacion = notificacion.FechaCreacion
    };
}

    // Convertir préstamo a DTO
    private static PrestamoDTO ConvertirDTO(Prestamo prestamo)
    {
        return new PrestamoDTO
        {
            Id = prestamo.Id,
            UsuarioId = prestamo.UsuarioId,
            Cliente = $"{prestamo.Usuario.Nombres} {prestamo.Usuario.Apellidos}",
            TipoPrestamoId = prestamo.TipoPrestamoId,
            TipoPrestamo = prestamo.TipoPrestamo.Nombre,
            MontoSolicitado = prestamo.MontoSolicitado,
            TasaInteresAnual = prestamo.TasaInteresAnual,
            PlazoMeses = prestamo.PlazoMeses,
            MontoTotal = prestamo.MontoTotal,
            SaldoPendiente = prestamo.SaldoPendiente,
            Estado = prestamo.Estado,
            FechaSolicitud = prestamo.FechaSolicitud,
            FechaAprobacion = prestamo.FechaAprobacion
        };
    }

    // Registrar una solicitud de préstamo
    public async Task<(bool Exito, string Mensaje,
        PrestamoDTO? Datos)> SolicitarAsync(
        int usuarioId,
        SolicitarPrestamoDTO dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Id == usuarioId && u.Estado);

        if (usuario == null)
        {
            return (false,
                "El usuario no existe o está inactivo.",
                null);
        }

        var tipoPrestamo = await _context.TiposPrestamo
            .FirstOrDefaultAsync(t =>
                t.Id == dto.TipoPrestamoId && t.Estado);

        if (tipoPrestamo == null)
        {
            return (false,
                "El tipo de préstamo no existe o está inactivo.",
                null);
        }

        if (dto.MontoSolicitado < tipoPrestamo.MontoMinimo ||
            dto.MontoSolicitado > tipoPrestamo.MontoMaximo)
        {
            return (false,
                $"El monto debe estar entre S/ {tipoPrestamo.MontoMinimo:F2} " +
                $"y S/ {tipoPrestamo.MontoMaximo:F2}.",
                null);
        }

        if (dto.MontoSolicitado !=
            Math.Round(dto.MontoSolicitado, 2))
        {
            return (false,
                "El monto solicitado debe tener como máximo dos decimales.",
                null);
        }

        if (dto.PlazoMeses < 1 ||
            dto.PlazoMeses > tipoPrestamo.PlazoMaximoMeses)
        {
            return (false,
                $"El plazo debe estar entre 1 y " +
                $"{tipoPrestamo.PlazoMaximoMeses} meses.",
                null);
        }

        string motivo = dto.Motivo.Trim();

        if (motivo.Length < 10 || motivo.Length > 500)
        {
            return (false,
                "El motivo debe contener entre 10 y 500 caracteres.",
                null);
        }

        var prestamo = new Prestamo
        {
            UsuarioId = usuarioId,
            Usuario = usuario,
            TipoPrestamoId = tipoPrestamo.Id,
            TipoPrestamo = tipoPrestamo,
            MontoSolicitado = dto.MontoSolicitado,
            TasaInteresAnual = tipoPrestamo.TasaInteresAnual,
            PlazoMeses = dto.PlazoMeses,
            MontoTotal = 0,
            SaldoPendiente = 0,
            Motivo = motivo,
            Estado = "Pendiente",
            FechaSolicitud = DateTime.UtcNow,
            FechaAprobacion = null,
            Observaciones = null
        };

        _context.Prestamos.Add(prestamo);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (false,
                "No se pudo registrar la solicitud de préstamo.",
                null);
        }

        return (true,
            "Solicitud de préstamo registrada correctamente.",
            ConvertirDTO(prestamo));
    }

    // Listar todos los préstamos (Administrador)
    public async Task<List<PrestamoDTO>> ListarAsync()
    {
        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Include(p => p.Usuario)
            .Include(p => p.TipoPrestamo)
            .OrderByDescending(p => p.FechaSolicitud)
            .ToListAsync();

        return prestamos.Select(ConvertirDTO).ToList();
    }

    // Listar los préstamos del cliente autenticado
    public async Task<List<PrestamoDTO>> MisPrestamosAsync(
        int usuarioId)
    {
        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Include(p => p.Usuario)
            .Include(p => p.TipoPrestamo)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.FechaSolicitud)
            .ToListAsync();

        return prestamos.Select(ConvertirDTO).ToList();
    }

    // Consultar el detalle de un préstamo
    public async Task<PrestamoDetalleDTO?> ObtenerPorIdAsync(
        int id,
        int usuarioId,
        bool esAdministrador)
    {
        var prestamo = await _context.Prestamos
            .AsNoTracking()
            .Include(p => p.Usuario)
            .Include(p => p.TipoPrestamo)
            .FirstOrDefaultAsync(p =>
                p.Id == id &&
                (esAdministrador || p.UsuarioId == usuarioId));

        if (prestamo == null)
        {
            return null;
        }

        return new PrestamoDetalleDTO
        {
            Id = prestamo.Id,
            UsuarioId = prestamo.UsuarioId,
            Cliente = $"{prestamo.Usuario.Nombres} {prestamo.Usuario.Apellidos}",
            TipoPrestamoId = prestamo.TipoPrestamoId,
            TipoPrestamo = prestamo.TipoPrestamo.Nombre,
            MontoSolicitado = prestamo.MontoSolicitado,
            TasaInteresAnual = prestamo.TasaInteresAnual,
            PlazoMeses = prestamo.PlazoMeses,
            MontoTotal = prestamo.MontoTotal,
            SaldoPendiente = prestamo.SaldoPendiente,
            Estado = prestamo.Estado,
            FechaSolicitud = prestamo.FechaSolicitud,
            FechaAprobacion = prestamo.FechaAprobacion,
            Dni = prestamo.Usuario.Dni,
            Correo = prestamo.Usuario.Correo,
            Telefono = prestamo.Usuario.Telefono,
            Motivo = prestamo.Motivo,
            Observaciones = prestamo.Observaciones
        };
    }

    // Filtrar préstamos por estado
    public async Task<List<PrestamoDTO>> FiltrarAsync(
        string? estado)
    {
        var consulta = _context.Prestamos
            .AsNoTracking()
            .Include(p => p.Usuario)
            .Include(p => p.TipoPrestamo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            string estadoFiltro = estado.Trim().ToLower();

            consulta = consulta.Where(p =>
                p.Estado.ToLower() == estadoFiltro);
        }

        var prestamos = await consulta
            .OrderByDescending(p => p.FechaSolicitud)
            .ToListAsync();

        return prestamos.Select(ConvertirDTO).ToList();
    }

    // Calcular y generar el cronograma de cuotas
    private static List<Cuota> GenerarCuotas(
    Prestamo prestamo,
    DateTime fechaAprobacion)
{
    var cuotas = new List<Cuota>();

    decimal capital = prestamo.MontoSolicitado;
    decimal tasaMensual = prestamo.TasaInteresAnual / 100m / 12m;
    int plazo = prestamo.PlazoMeses;

    decimal cuotaMensual;

    if (tasaMensual == 0)
    {
        cuotaMensual = capital / plazo;
    }
    else
    {
        double tasa = (double)tasaMensual;

        cuotaMensual = capital * tasaMensual /
            (decimal)(1 - Math.Pow(1 + tasa, -plazo));
    }

    cuotaMensual = Math.Round(
        cuotaMensual, 2, MidpointRounding.AwayFromZero);

    decimal saldoCapital = capital;

    for (int i = 1; i <= plazo; i++)
    {
        decimal interes = Math.Round(
            saldoCapital * tasaMensual,
            2,
            MidpointRounding.AwayFromZero);

        decimal amortizacion = cuotaMensual - interes;

        if (i == plazo || amortizacion > saldoCapital)
        {
            amortizacion = saldoCapital;
        }

        decimal montoCuota = amortizacion + interes;

        cuotas.Add(new Cuota
        {
            PrestamoId = prestamo.Id,
            NumeroCuota = i,
            Monto = montoCuota,
            MontoPagado = 0,
            FechaVencimiento = fechaAprobacion.AddMonths(i),
            FechaPago = null,
            Estado = "Pendiente"
        });

        saldoCapital -= amortizacion;
    }

    return cuotas;
}

    // Aprobar una solicitud de préstamo
public async Task<(bool Exito, string Mensaje)> AprobarAsync(
    int id,
    AprobarPrestamoDTO dto)
{
    Notificacion notificacion;

    await using (var transaccion =
        await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable))
    {
        try
        {
            var prestamo = await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Cuotas)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prestamo == null)
            {
                return (false,
                    "Préstamo no encontrado.");
            }

            if (prestamo.Estado != "Pendiente")
            {
                return (false,
                    "Solo se pueden aprobar préstamos pendientes.");
            }

            if (!prestamo.Usuario.Estado)
            {
                return (false,
                    "El cliente se encuentra inactivo.");
            }

            if (prestamo.Cuotas.Any())
            {
                return (false,
                    "El préstamo ya tiene cuotas generadas.");
            }

            if (prestamo.MontoSolicitado <= 0 ||
                prestamo.PlazoMeses <= 0 ||
                prestamo.TasaInteresAnual < 0)
            {
                return (false,
                    "Las condiciones financieras no son válidas.");
            }

            DateTime fechaAprobacion = DateTime.UtcNow;

            var cuotas = GenerarCuotas(
                prestamo, fechaAprobacion);

            foreach (var cuota in cuotas)
            {
                prestamo.Cuotas.Add(cuota);
            }

            prestamo.MontoTotal =
                cuotas.Sum(c => c.Monto);

            prestamo.SaldoPendiente =
                prestamo.MontoTotal;

            prestamo.Estado = "Aprobado";

            prestamo.FechaAprobacion =
                fechaAprobacion;

            prestamo.Observaciones =
                dto.Observaciones?.Trim();

            // Crear notificación automática
            notificacion = new Notificacion
            {
                UsuarioId = prestamo.UsuarioId,

                Titulo = "Préstamo aprobado",

                Mensaje =
                    $"Tu solicitud de préstamo #{prestamo.Id} " +
                    $"por S/ {prestamo.MontoSolicitado:F2} " +
                    "ha sido aprobada correctamente. " +
                    $"Se han generado {prestamo.PlazoMeses} cuotas. " +
                    "Consulta tu cronograma de pagos.",

                Tipo = "PrestamoAprobado",

                Leida = false,

                FechaCreacion = DateTime.UtcNow
            };

            _context.Notificaciones.Add(notificacion);

            // Guardar préstamo, cuotas y notificación
            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();

            return (false,
                "No se pudo aprobar el préstamo.");
        }
    }

    // Enviar después de confirmar la transacción
    await _notificacionService.EnviarTiempoRealAsync(
        notificacion.UsuarioId,
        ConvertirNotificacionDTO(notificacion));

    return (true,
        "Préstamo aprobado y cuotas generadas correctamente.");
}

    // Rechazar una solicitud de préstamo
public async Task<(bool Exito, string Mensaje)> RechazarAsync(
    int id,
    RechazarPrestamoDTO dto)
{
    Notificacion notificacion;

    await using (var transaccion =
        await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable))
    {
        try
        {
            var prestamo = await _context.Prestamos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prestamo == null)
            {
                return (false,
                    "Préstamo no encontrado.");
            }

            if (prestamo.Estado != "Pendiente")
            {
                return (false,
                    "Solo se pueden rechazar préstamos pendientes.");
            }

            string motivo = dto.Motivo.Trim();

            if (motivo.Length < 10 ||
                motivo.Length > 500)
            {
                return (false,
                    "El motivo debe contener entre 10 y 500 caracteres.");
            }

            prestamo.Estado = "Rechazado";
            prestamo.Observaciones = motivo;
            prestamo.FechaAprobacion = null;
            prestamo.MontoTotal = 0;
            prestamo.SaldoPendiente = 0;

            // Crear notificación automática
            notificacion = new Notificacion
            {
                UsuarioId = prestamo.UsuarioId,

                Titulo = "Préstamo rechazado",

                Mensaje =
                    $"Tu solicitud de préstamo #{prestamo.Id} " +
                    $"por S/ {prestamo.MontoSolicitado:F2} " +
                    "ha sido rechazada. " +
                    "Consulta las observaciones de tu solicitud " +
                    "para conocer más detalles.",

                Tipo = "PrestamoRechazado",

                Leida = false,

                FechaCreacion = DateTime.UtcNow
            };

            _context.Notificaciones.Add(notificacion);

            // Guardar préstamo y notificación
            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();

            return (false,
                "No se pudo rechazar el préstamo.");
        }
    }

    // Enviar después de confirmar la transacción
    await _notificacionService.EnviarTiempoRealAsync(
        notificacion.UsuarioId,
        ConvertirNotificacionDTO(notificacion));

    return (true,
        "Solicitud de préstamo rechazada correctamente.");
}
}