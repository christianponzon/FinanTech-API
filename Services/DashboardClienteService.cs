using System.Globalization;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class DashboardClienteService
{
    private readonly ApplicationDbContext _context;

    public DashboardClienteService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static DateTime ObtenerFechaActual()
    {
        return DateTime.UtcNow.AddHours(-5);
    }

    private static decimal CalcularSaldo(Cuota cuota)
    {
        return Math.Max(0m, cuota.Monto - cuota.MontoPagado);
    }

    private static bool EsPrestamoActivo(string estado)
    {
        return estado == "Aprobado" || estado == "En pago";
    }

    private static bool EsPrestamoAprobado(string estado)
    {
        return EsPrestamoActivo(estado) || estado == "Finalizado";
    }

    private static string ObtenerEstadoCuota(
        Cuota cuota,
        DateTime hoy)
    {
        if (CalcularSaldo(cuota) <= 0)
            return "Pagada";

        if (cuota.FechaVencimiento.Date < hoy.Date)
            return "Vencida";

        if (cuota.MontoPagado > 0)
            return "Parcial";

        return "Pendiente";
    }

    private static decimal CalcularPorcentaje(
        decimal pagado,
        decimal total)
    {
        if (total <= 0)
            return 0;

        return Math.Round(
            Math.Clamp(pagado / total * 100, 0m, 100m),
            2
        );
    }

    // ==========================================
    // 1. RESUMEN GENERAL DEL CLIENTE
    // ==========================================

    public async Task<DashboardClienteResumenDTO?>
        ObtenerResumenAsync(int usuarioId)
    {
        var hoy = ObtenerFechaActual().Date;

        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u =>
                u.Id == usuarioId &&
                u.Estado &&
                u.Rol.Nombre == "Cliente");

        if (usuario == null)
            return null;

        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId)
            .ToListAsync();

        var cuotas = await _context.Cuotas
            .AsNoTracking()
            .Where(c => c.Prestamo.UsuarioId == usuarioId)
            .ToListAsync();

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId &&
                p.Estado == "Confirmado")
            .ToListAsync();

        var prestamosAprobados = prestamos
            .Where(p => EsPrestamoAprobado(p.Estado))
            .ToList();

        var totalPagado = pagos.Sum(p => p.Monto);

        var totalFinanciado = prestamosAprobados
            .Sum(p => p.MontoTotal);

        var proximaCuota = cuotas
            .Where(c =>
                CalcularSaldo(c) > 0 &&
                c.FechaVencimiento.Date >= hoy)
            .OrderBy(c => c.FechaVencimiento)
            .ThenBy(c => c.Id)
            .FirstOrDefault();

        return new DashboardClienteResumenDTO
        {
            UsuarioId = usuario.Id,

            NombreCompleto =
                $"{usuario.Nombres} {usuario.Apellidos}",

            TotalPrestamos = prestamos.Count,

            PrestamosActivos = prestamos.Count(p =>
                EsPrestamoActivo(p.Estado)),

            PrestamosPendientes = prestamos.Count(p =>
                p.Estado == "Pendiente"),

            PrestamosRechazados = prestamos.Count(p =>
                p.Estado == "Rechazado"),

            PrestamosFinalizados = prestamos.Count(p =>
                p.Estado == "Finalizado"),

            TotalMontoSolicitado = prestamos
                .Sum(p => p.MontoSolicitado),

            TotalMontoAprobado = prestamosAprobados
                .Sum(p => p.MontoSolicitado),

            TotalPagado = totalPagado,

            SaldoPendiente = prestamosAprobados
                .Sum(p => p.SaldoPendiente),

            TotalCuotas = cuotas.Count,

            CuotasPagadas = cuotas.Count(c =>
                ObtenerEstadoCuota(c, hoy) == "Pagada"),

            CuotasPendientes = cuotas.Count(c =>
                ObtenerEstadoCuota(c, hoy) == "Pendiente"),

            CuotasParciales = cuotas.Count(c =>
                ObtenerEstadoCuota(c, hoy) == "Parcial"),

            CuotasVencidas = cuotas.Count(c =>
                ObtenerEstadoCuota(c, hoy) == "Vencida"),

            TotalPagos = pagos.Count,

            PorcentajePagado = CalcularPorcentaje(
                totalPagado,
                totalFinanciado),

            ProximoVencimiento =
                proximaCuota?.FechaVencimiento,

            MontoProximaCuota = proximaCuota == null
                ? 0
                : CalcularSaldo(proximaCuota)
        };
    }

    // ==========================================
    // 2. PRESTAMOS ACTIVOS DEL CLIENTE
    // ==========================================

    public async Task<List<PrestamoActivoClienteDTO>>
        ObtenerPrestamosActivosAsync(int usuarioId)
    {
        var hoy = ObtenerFechaActual().Date;

        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Include(p => p.TipoPrestamo)
            .Include(p => p.Cuotas)
            .Where(p =>
                p.UsuarioId == usuarioId &&
                (p.Estado == "Aprobado" ||
                 p.Estado == "En pago"))
            .OrderByDescending(p => p.FechaSolicitud)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return prestamos.Select(p =>
        {
            var cuotas = p.Cuotas.ToList();

            var totalPagado = cuotas
                .Sum(c => c.MontoPagado);

            var proximaCuota = cuotas
                .Where(c =>
                    CalcularSaldo(c) > 0 &&
                    c.FechaVencimiento.Date >= hoy)
                .OrderBy(c => c.FechaVencimiento)
                .ThenBy(c => c.Id)
                .FirstOrDefault();

            return new PrestamoActivoClienteDTO
            {
                Id = p.Id,

                TipoPrestamo = p.TipoPrestamo.Nombre,

                MontoSolicitado = p.MontoSolicitado,
                TasaInteresAnual = p.TasaInteresAnual,
                PlazoMeses = p.PlazoMeses,

                MontoTotal = p.MontoTotal,
                TotalPagado = totalPagado,
                SaldoPendiente = p.SaldoPendiente,

                TotalCuotas = cuotas.Count,

                CuotasPagadas = cuotas.Count(c =>
                    ObtenerEstadoCuota(c, hoy) == "Pagada"),

                CuotasPendientes = cuotas.Count(c =>
                    ObtenerEstadoCuota(c, hoy) == "Pendiente"),

                CuotasParciales = cuotas.Count(c =>
                    ObtenerEstadoCuota(c, hoy) == "Parcial"),

                CuotasVencidas = cuotas.Count(c =>
                    ObtenerEstadoCuota(c, hoy) == "Vencida"),

                PorcentajePagado = CalcularPorcentaje(
                    totalPagado,
                    p.MontoTotal),

                FechaSolicitud = p.FechaSolicitud,
                FechaAprobacion = p.FechaAprobacion,

                ProximoVencimiento =
                    proximaCuota?.FechaVencimiento,

                MontoProximaCuota = proximaCuota == null
                    ? 0
                    : CalcularSaldo(proximaCuota),

                Estado = p.Estado
            };
        }).ToList();
    }

    // ==========================================
    // 3. PROXIMAS CUOTAS
    // ==========================================

    public async Task<List<ProximaCuotaDTO>>
        ObtenerProximasCuotasAsync(
            int usuarioId,
            int cantidad = 5)
    {
        var hoy = ObtenerFechaActual().Date;

        cantidad = Math.Clamp(cantidad, 1, 100);

        var cuotas = await _context.Cuotas
            .AsNoTracking()
            .Include(c => c.Prestamo)
            .ThenInclude(p => p.TipoPrestamo)
            .Where(c =>
                c.Prestamo.UsuarioId == usuarioId &&
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento >= hoy &&
                (c.Prestamo.Estado == "Aprobado" ||
                 c.Prestamo.Estado == "En pago"))
            .OrderBy(c => c.FechaVencimiento)
            .ThenBy(c => c.Id)
            .Take(cantidad)
            .ToListAsync();

        return cuotas.Select(c => new ProximaCuotaDTO
        {
            Id = c.Id,
            PrestamoId = c.PrestamoId,

            TipoPrestamo = c.Prestamo.TipoPrestamo.Nombre,

            NumeroCuota = c.NumeroCuota,

            Monto = c.Monto,
            MontoPagado = c.MontoPagado,
            SaldoPendiente = CalcularSaldo(c),

            FechaVencimiento = c.FechaVencimiento,

            DiasRestantes =
                (c.FechaVencimiento.Date - hoy).Days,

            Estado = ObtenerEstadoCuota(c, hoy)

        }).ToList();
    }

    // ==========================================
    // 4. ULTIMOS PAGOS DEL CLIENTE
    // ==========================================

    public async Task<List<UltimoPagoClienteDTO>>
        ObtenerUltimosPagosAsync(
            int usuarioId,
            int cantidad = 10)
    {
        cantidad = Math.Clamp(cantidad, 1, 100);

        return await _context.Pagos
            .AsNoTracking()
            .Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId &&
                p.Estado == "Confirmado")
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.Id)
            .Take(cantidad)
            .Select(p => new UltimoPagoClienteDTO
            {
                Id = p.Id,

                PrestamoId = p.Cuota.PrestamoId,
                CuotaId = p.CuotaId,
                NumeroCuota = p.Cuota.NumeroCuota,

                TipoPrestamo =
                    p.Cuota.Prestamo.TipoPrestamo.Nombre,

                Monto = p.Monto,

                MetodoPago = p.MetodoPago,
                CodigoOperacion = p.CodigoOperacion,
                Estado = p.Estado,

                FechaPago = p.FechaPago

            })
            .ToListAsync();
    }

    // ==========================================
    // 5. HISTORIAL MENSUAL DE PAGOS
    // ==========================================

    public async Task<List<HistorialPagoMensualDTO>>
        ObtenerHistorialPagosAsync(
            int usuarioId,
            int meses = 6)
    {
        meses = Math.Clamp(meses, 1, 24);

        var fechaActual = ObtenerFechaActual();

        var mesActual = new DateTime(
            fechaActual.Year,
            fechaActual.Month,
            1);

        var fechaInicio = mesActual.AddMonths(-(meses - 1));

        var fechaFin = mesActual.AddMonths(1);

        var inicioUtc = fechaInicio.AddHours(5);
        var finUtc = fechaFin.AddHours(5);

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(p =>
                p.Cuota.Prestamo.UsuarioId == usuarioId &&
                p.Estado == "Confirmado" &&
                p.FechaPago >= inicioUtc &&
                p.FechaPago < finUtc)
            .Select(p => new
            {
                p.Monto,
                p.FechaPago
            })
            .ToListAsync();

        var resultado = new List<HistorialPagoMensualDTO>();

        var cultura = new CultureInfo("es-PE");

        for (int i = 0; i < meses; i++)
        {
            var mes = fechaInicio.AddMonths(i);

            var inicioMesUtc = mes.AddHours(5);

            var finMesUtc = mes
                .AddMonths(1)
                .AddHours(5);

            var pagosMes = pagos
                .Where(p =>
                    p.FechaPago >= inicioMesUtc &&
                    p.FechaPago < finMesUtc)
                .ToList();

            resultado.Add(new HistorialPagoMensualDTO
            {
                Anio = mes.Year,
                Mes = mes.Month,

                NombreMes = cultura.TextInfo.ToTitleCase(
                    mes.ToString("MMMM", cultura)),

                TotalPagado = pagosMes.Sum(p => p.Monto),

                CantidadPagos = pagosMes.Count
            });
        }

        return resultado;
    }

    // ==========================================
    // 6. PRESTAMOS POR ESTADO
    // ==========================================

    public async Task<List<PrestamosPorEstadoDTO>>
        ObtenerPrestamosPorEstadoAsync(int usuarioId)
    {
        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId)
            .Select(p => p.Estado)
            .ToListAsync();

        var estados = new[]
        {
            "Pendiente",
            "Aprobado",
            "Rechazado",
            "En pago",
            "Finalizado"
        };

        var total = prestamos.Count;

        return estados.Select(estado =>
        {
            var cantidad = prestamos.Count(p =>
                p == estado);

            return new PrestamosPorEstadoDTO
            {
                Estado = estado,

                Cantidad = cantidad,

                Porcentaje = total == 0
                    ? 0
                    : Math.Round(
                        (decimal)cantidad / total * 100,
                        2)
            };
        }).ToList();
    }
}