using System.Data;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class PagoService
{
    private readonly ApplicationDbContext _context;
    private readonly NotificacionService _notificacionService;

    private static readonly string[] MetodosPermitidos =
    {
        "Efectivo",
        "Transferencia bancaria",
        "Tarjeta",
        "Yape",
        "Plin",
        "Depósito bancario"
    };

    public PagoService(
        ApplicationDbContext context,
        NotificacionService notificacionService)
    {
        _context = context;
        _notificacionService = notificacionService;
    }

    // Obtener fecha actual de Perú
    private static DateTime ObtenerFechaActual()
    {
        return DateTime.UtcNow.AddHours(-5).Date;
    }

    // Calcular saldo pendiente de una cuota
    private static decimal CalcularSaldo(Cuota cuota)
    {
        return Math.Max(0m, cuota.Monto - cuota.MontoPagado);
    }

    // Determinar estado de la cuota
    private static string ObtenerEstadoCuota(Cuota cuota)
    {
        if (CalcularSaldo(cuota) <= 0)
            return "Pagada";

        if (cuota.FechaVencimiento.Date < ObtenerFechaActual())
            return "Vencida";

        if (cuota.MontoPagado > 0)
            return "Parcial";

        return "Pendiente";
    }

    // Convertir pago a DTO
    private static PagoDTO ConvertirDTO(Pago pago)
    {
        return new PagoDTO
        {
            Id = pago.Id,
            CuotaId = pago.CuotaId,
            PrestamoId = pago.Cuota.PrestamoId,
            NumeroCuota = pago.Cuota.NumeroCuota,
            Monto = pago.Monto,
            MetodoPago = pago.MetodoPago,
            CodigoOperacion = pago.CodigoOperacion,
            Estado = pago.Estado,
            FechaPago = pago.FechaPago
        };
    }

    // Convertir pago a DTO detallado
    private static PagoDetalleDTO ConvertirDetalleDTO(Pago pago)
    {
        var cuota = pago.Cuota;
        var prestamo = cuota.Prestamo;
        var usuario = prestamo.Usuario;

        return new PagoDetalleDTO
        {
            Id = pago.Id,
            CuotaId = pago.CuotaId,
            PrestamoId = cuota.PrestamoId,
            NumeroCuota = cuota.NumeroCuota,

            Monto = pago.Monto,
            MetodoPago = pago.MetodoPago,
            CodigoOperacion = pago.CodigoOperacion,
            Estado = pago.Estado,
            FechaPago = pago.FechaPago,

            UsuarioId = usuario.Id,
            Cliente = usuario.Nombres + " " + usuario.Apellidos,
            Dni = usuario.Dni,
            Correo = usuario.Correo,

            TipoPrestamo = prestamo.TipoPrestamo.Nombre,

            MontoCuota = cuota.Monto,
            MontoPagadoCuota = cuota.MontoPagado,
            SaldoPendienteCuota = CalcularSaldo(cuota),

            SaldoPendientePrestamo = prestamo.SaldoPendiente,

            EstadoCuota = ObtenerEstadoCuota(cuota),
            EstadoPrestamo = prestamo.Estado
        };
    }

    // Consulta base con relaciones
    private IQueryable<Pago> ConsultaBase()
    {
        return _context.Pagos
            .AsNoTracking()
            .Include(p => p.Cuota)
                .ThenInclude(c => c.Prestamo)
                    .ThenInclude(p => p.Usuario)
            .Include(p => p.Cuota)
                .ThenInclude(c => c.Prestamo)
                    .ThenInclude(p => p.TipoPrestamo);
    }

    // Registrar un nuevo pago
    public async Task<(
        bool Exito,
        string Mensaje,
        PagoDTO? Datos)> RegistrarAsync(RegistrarPagoDTO dto)
    {
        if (dto.Monto <= 0)
        {
            return (false,
                "El monto debe ser mayor a cero.", null);
        }

        if (decimal.Round(dto.Monto, 2) != dto.Monto)
        {
            return (false,
                "El monto solo puede tener dos decimales.", null);
        }

        string metodoIngresado = dto.MetodoPago.Trim();

        string? metodoPago = MetodosPermitidos
            .FirstOrDefault(m => string.Equals(
                m,
                metodoIngresado,
                StringComparison.OrdinalIgnoreCase));

        if (metodoPago == null)
        {
            return (false,
                "El método de pago no es válido.", null);
        }

        string codigoOperacion = dto.CodigoOperacion
            .Trim()
            .ToUpperInvariant();

        if (codigoOperacion.Length < 3 ||
            codigoOperacion.Length > 100)
        {
            return (false,
                "El código de operación no es válido.", null);
        }

        var notificaciones = new List<Notificacion>();
        PagoDTO resultado;

        await using (var transaccion =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable))
        {

            try
            {
                // Buscar cuota y préstamo
                var cuota = await _context.Cuotas
                    .Include(c => c.Prestamo)
                        .ThenInclude(p => p.Cuotas)
                    .FirstOrDefaultAsync(c => c.Id == dto.CuotaId);

                if (cuota == null)
                {
                    return (false,
                        "Cuota no encontrada.", null);
                }

                var prestamo = cuota.Prestamo;

                // Validar estado del préstamo
                if (prestamo.Estado != "Aprobado" &&
                    prestamo.Estado != "En pago")
                {
                    return (false,
                        "El préstamo no permite registrar pagos.",
                        null);
                }

                // Validar saldo de la cuota
                decimal saldoCuota = CalcularSaldo(cuota);

                if (saldoCuota <= 0)
                {
                    return (false,
                        "La cuota ya se encuentra pagada.", null);
                }

                if (dto.Monto > saldoCuota)
                {
                    return (false,
                        "El monto supera el saldo pendiente de la cuota.",
                        null);
                }

                // Validar código de operación duplicado
                bool codigoExiste = await _context.Pagos
                    .AnyAsync(p =>
                        p.CodigoOperacion == codigoOperacion);

                if (codigoExiste)
                {
                    return (false,
                        "El código de operación ya está registrado.",
                        null);
                }

                DateTime fechaPago = DateTime.UtcNow;

                // Crear pago
                var pago = new Pago
                {
                    CuotaId = cuota.Id,
                    Cuota = cuota,
                    Monto = dto.Monto,
                    MetodoPago = metodoPago,
                    CodigoOperacion = codigoOperacion,
                    Estado = "Confirmado",
                    FechaPago = fechaPago
                };

                _context.Pagos.Add(pago);

                // Actualizar cuota
                cuota.MontoPagado += dto.Monto;

                cuota.Estado = ObtenerEstadoCuota(cuota);

                if (cuota.Estado == "Pagada")
                {
                    cuota.FechaPago = fechaPago;
                }

                // Actualizar saldo total del préstamo
                prestamo.SaldoPendiente = prestamo.Cuotas
                    .Sum(c => CalcularSaldo(c));

                // Actualizar estado del préstamo
                bool todasPagadas = prestamo.Cuotas
                    .All(c => CalcularSaldo(c) == 0);

                if (todasPagadas)
                {
                    prestamo.Estado = "Finalizado";
                    prestamo.SaldoPendiente = 0;
                }
                else
                {
                    prestamo.Estado = "En pago";
                }

                // Crear notificación de pago confirmado
                notificaciones.Add(new Notificacion
                {
                    UsuarioId = prestamo.UsuarioId,
                    Titulo = "Pago confirmado",
                    Mensaje = $"Tu pago de S/ {pago.Monto:F2} correspondiente " +
                        $"a la cuota N.º {cuota.NumeroCuota} del préstamo " +
                        $"#{prestamo.Id} fue registrado correctamente. " +
                        $"Saldo pendiente de la cuota: S/ {CalcularSaldo(cuota):F2}.",
                    Tipo = "PagoConfirmado",
                    Leida = false,
                    FechaCreacion = fechaPago
                });

                if (todasPagadas)
                {
                    notificaciones.Add(new Notificacion
                    {
                        UsuarioId = prestamo.UsuarioId,
                        Titulo = "¡Préstamo finalizado!",
                        Mensaje = $"Has completado todos los pagos del préstamo " +
                            $"#{prestamo.Id}. Tu saldo pendiente es S/ 0.00.",
                        Tipo = "PrestamoFinalizado",
                        Leida = false,
                        FechaCreacion = fechaPago
                    });
                }

                _context.Notificaciones.AddRange(notificaciones);

                // Guardar pago, cuota, préstamo y notificaciones
                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                resultado = ConvertirDTO(pago);
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return (false,
                    "No se pudo registrar el pago. Verifique los datos.",
                    null);
            }
        }

        // Enviar eventos únicamente después de confirmar la transacción
        foreach (var notificacion in notificaciones)
        {
            await _notificacionService.EnviarTiempoRealAsync(
                notificacion.UsuarioId,
                new NotificacionDTO
                {
                    Id = notificacion.Id,
                    Titulo = notificacion.Titulo,
                    Mensaje = notificacion.Mensaje,
                    Tipo = notificacion.Tipo,
                    Leida = notificacion.Leida,
                    FechaCreacion = notificacion.FechaCreacion
                });
        }

        return (true, "Pago registrado correctamente.", resultado);
    }

    // Listar todos los pagos
    public async Task<List<PagoDetalleDTO>> ListarAsync()
    {
        var pagos = await ConsultaBase()
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return pagos
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Consultar pago por ID
    public async Task<PagoDetalleDTO?> ObtenerPorIdAsync(
        int id,
        int usuarioId,
        bool esAdministrador)
    {
        var consulta = ConsultaBase()
            .Where(p => p.Id == id);

        if (!esAdministrador)
        {
            consulta = consulta.Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId);
        }

        var pago = await consulta.FirstOrDefaultAsync();

        return pago == null
            ? null
            : ConvertirDetalleDTO(pago);
    }

    // Consultar pagos del cliente autenticado
    public async Task<List<PagoDetalleDTO>> MisPagosAsync(
        int usuarioId)
    {
        var pagos = await ConsultaBase()
            .Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId)
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return pagos
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Consultar pagos de un préstamo
    public async Task<List<PagoDetalleDTO>?> PorPrestamoAsync(
        int prestamoId,
        int usuarioId,
        bool esAdministrador)
    {
        var prestamoConsulta = _context.Prestamos
            .AsNoTracking()
            .Where(p => p.Id == prestamoId);

        if (!esAdministrador)
        {
            prestamoConsulta = prestamoConsulta.Where(
                p => p.UsuarioId == usuarioId);
        }

        if (!await prestamoConsulta.AnyAsync())
        {
            return null;
        }

        var consulta = ConsultaBase()
            .Where(p => p.Cuota.PrestamoId == prestamoId);

        if (!esAdministrador)
        {
            consulta = consulta.Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId);
        }

        var pagos = await consulta
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return pagos
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Consultar pagos de una cuota
    public async Task<List<PagoDetalleDTO>?> PorCuotaAsync(
        int cuotaId,
        int usuarioId,
        bool esAdministrador)
    {
        var cuotaConsulta = _context.Cuotas
            .AsNoTracking()
            .Where(c => c.Id == cuotaId);

        if (!esAdministrador)
        {
            cuotaConsulta = cuotaConsulta.Where(c =>
                c.Prestamo.UsuarioId == usuarioId);
        }

        if (!await cuotaConsulta.AnyAsync())
        {
            return null;
        }

        var consulta = ConsultaBase()
            .Where(p => p.CuotaId == cuotaId);

        if (!esAdministrador)
        {
            consulta = consulta.Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId);
        }

        var pagos = await consulta
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return pagos
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Generar datos del comprobante
    public async Task<ComprobantePagoDTO?> ObtenerComprobanteAsync(
        int id,
        int usuarioId,
        bool esAdministrador)
    {
        var consulta = ConsultaBase()
            .Where(p => p.Id == id);

        if (!esAdministrador)
        {
            consulta = consulta.Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId);
        }

        var pago = await consulta.FirstOrDefaultAsync();

        if (pago == null)
        {
            return null;
        }

        var cuota = pago.Cuota;
        var prestamo = cuota.Prestamo;
        var usuario = prestamo.Usuario;

        return new ComprobantePagoDTO
        {
            NumeroComprobante = $"COMP-{pago.Id:D6}",
            Empresa = "FinanTech Solutions",

            PagoId = pago.Id,
            PrestamoId = prestamo.Id,
            CuotaId = cuota.Id,
            NumeroCuota = cuota.NumeroCuota,

            Cliente = usuario.Nombres + " " + usuario.Apellidos,
            Dni = usuario.Dni,

            TipoPrestamo = prestamo.TipoPrestamo.Nombre,

            MontoPagado = pago.Monto,
            Moneda = "PEN",

            MetodoPago = pago.MetodoPago,
            CodigoOperacion = pago.CodigoOperacion,

            FechaPago = pago.FechaPago,
            EstadoPago = pago.Estado
        };
    }
}