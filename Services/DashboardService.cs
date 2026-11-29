using System.Globalization;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class DashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static DateTime ObtenerFechaActual()
    {
        return DateTime.UtcNow.AddHours(-5);
    }

    // ==========================================
    // 1. RESUMEN GENERAL DEL DASHBOARD
    // ==========================================

    public async Task<DashboardResumenDTO> ObtenerResumenAsync()
    {
        var hoy = ObtenerFechaActual().Date;

        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var inicioMesUtc = inicioMes.AddHours(5);
        var finMesUtc = inicioMes.AddMonths(1).AddHours(5);

        var clientes = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Rol.Nombre == "Cliente")
            .Select(u => new
            {
                u.Estado
            })
            .ToListAsync();

        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Select(p => new
            {
                p.Estado,
                p.MontoSolicitado,
                p.SaldoPendiente
            })
            .ToListAsync();

        var cuotas = await _context.Cuotas
            .AsNoTracking()
            .Select(c => new
            {
                c.Monto,
                c.MontoPagado,
                c.FechaVencimiento
            })
            .ToListAsync();

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(p => p.Estado == "Confirmado")
            .Select(p => new
            {
                p.Monto,
                p.FechaPago
            })
            .ToListAsync();

        var tiposActivos = await _context.TiposPrestamo
            .CountAsync(t => t.Estado);

        var prestamosAceptados = prestamos
            .Where(p =>
                p.Estado == "Aprobado" ||
                p.Estado == "En pago" ||
                p.Estado == "Finalizado")
            .ToList();

        return new DashboardResumenDTO
        {
            TotalClientes = clientes.Count,

            ClientesActivos = clientes.Count(c => c.Estado),

            ClientesInactivos = clientes.Count(c => !c.Estado),

            TotalPrestamos = prestamos.Count,

            PrestamosPendientes = prestamos.Count(
                p => p.Estado == "Pendiente"),

            PrestamosAprobados = prestamos.Count(
                p => p.Estado == "Aprobado"),

            PrestamosRechazados = prestamos.Count(
                p => p.Estado == "Rechazado"),

            PrestamosEnPago = prestamos.Count(
                p => p.Estado == "En pago"),

            PrestamosFinalizados = prestamos.Count(
                p => p.Estado == "Finalizado"),

            TotalMontoSolicitado = prestamos.Sum(
                p => p.MontoSolicitado),

            TotalMontoAprobado = prestamosAceptados.Sum(
                p => p.MontoSolicitado),

            TotalRecaudado = pagos.Sum(p => p.Monto),

            TotalSaldoPendiente = prestamosAceptados.Sum(
                p => p.SaldoPendiente),

            IngresosMesActual = pagos
                .Where(p =>
                    p.FechaPago >= inicioMesUtc &&
                    p.FechaPago < finMesUtc)
                .Sum(p => p.Monto),

            TotalCuotas = cuotas.Count,

            CuotasPagadas = cuotas.Count(
                c => c.MontoPagado >= c.Monto),

            CuotasPendientes = cuotas.Count(c =>
                c.MontoPagado == 0 &&
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento.Date >= hoy),

            CuotasParciales = cuotas.Count(c =>
                c.MontoPagado > 0 &&
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento.Date >= hoy),

            CuotasVencidas = cuotas.Count(c =>
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento.Date < hoy),

            TotalPagos = pagos.Count,

            TiposPrestamoActivos = tiposActivos
        };
    }

    // ==========================================
    // 2. INGRESOS MENSUALES
    // ==========================================

    public async Task<List<IngresoMensualDTO>>
        ObtenerIngresosMensualesAsync(int meses = 6)
    {
        meses = Math.Clamp(meses, 1, 24);

        var hoy = ObtenerFechaActual();

        var mesActual = new DateTime(
            hoy.Year, hoy.Month, 1);

        var fechaInicio = mesActual.AddMonths(-(meses - 1));

        var fechaFin = mesActual.AddMonths(1);

        var inicioUtc = fechaInicio.AddHours(5);
        var finUtc = fechaFin.AddHours(5);

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(p =>
                p.Estado == "Confirmado" &&
                p.FechaPago >= inicioUtc &&
                p.FechaPago < finUtc)
            .Select(p => new
            {
                p.Monto,
                p.FechaPago
            })
            .ToListAsync();

        var cultura = new CultureInfo("es-PE");

        var resultado = new List<IngresoMensualDTO>();

        for (int i = 0; i < meses; i++)
        {
            var mes = fechaInicio.AddMonths(i);

            var inicio = mes.AddHours(5);
            var fin = mes.AddMonths(1).AddHours(5);

            var pagosMes = pagos
                .Where(p =>
                    p.FechaPago >= inicio &&
                    p.FechaPago < fin)
                .ToList();

            resultado.Add(new IngresoMensualDTO
            {
                Anio = mes.Year,
                Mes = mes.Month,

                NombreMes = cultura.TextInfo.ToTitleCase(
                    mes.ToString("MMMM", cultura)),

                TotalIngresos = pagosMes.Sum(p => p.Monto),

                CantidadPagos = pagosMes.Count
            });
        }

        return resultado;
    }

    // ==========================================
    // 3. PRÉSTAMOS POR ESTADO
    // ==========================================

    public async Task<List<PrestamosPorEstadoDTO>>
        ObtenerPrestamosPorEstadoAsync()
    {
        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Select(p => p.Estado)
            .ToListAsync();

        string[] estados =
        {
            "Pendiente",
            "Aprobado",
            "Rechazado",
            "En pago",
            "Finalizado"
        };

        int total = prestamos.Count;

        var resultado = new List<PrestamosPorEstadoDTO>();

        foreach (var estado in estados)
        {
            int cantidad = prestamos.Count(
                p => p == estado);

            resultado.Add(new PrestamosPorEstadoDTO
            {
                Estado = estado,

                Cantidad = cantidad,

                Porcentaje = total == 0
                    ? 0
                    : Math.Round(
                        (decimal)cantidad / total * 100, 2)
            });
        }

        return resultado;
    }

    // ==========================================
    // 4. ÚLTIMOS PAGOS REGISTRADOS
    // ==========================================

    public async Task<List<UltimoPagoDTO>>
        ObtenerUltimosPagosAsync(int cantidad = 10)
    {
        cantidad = Math.Clamp(cantidad, 1, 100);

        return await _context.Pagos
            .AsNoTracking()
            .Where(p => p.Estado == "Confirmado")
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.Id)
            .Take(cantidad)
            .Select(p => new UltimoPagoDTO
            {
                Id = p.Id,

                PrestamoId = p.Cuota.PrestamoId,

                CuotaId = p.CuotaId,

                NumeroCuota = p.Cuota.NumeroCuota,

                Cliente =
                    p.Cuota.Prestamo.Usuario.Nombres + " " +
                    p.Cuota.Prestamo.Usuario.Apellidos,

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
    // 5. ÚLTIMAS SOLICITUDES DE PRÉSTAMOS
    // ==========================================

    public async Task<List<UltimaSolicitudDTO>>
        ObtenerUltimasSolicitudesAsync(int cantidad = 10)
    {
        cantidad = Math.Clamp(cantidad, 1, 100);

        return await _context.Prestamos
            .AsNoTracking()
            .OrderByDescending(p => p.FechaSolicitud)
            .ThenByDescending(p => p.Id)
            .Take(cantidad)
            .Select(p => new UltimaSolicitudDTO
            {
                Id = p.Id,

                UsuarioId = p.UsuarioId,

                Cliente =
                    p.Usuario.Nombres + " " +
                    p.Usuario.Apellidos,

                TipoPrestamo = p.TipoPrestamo.Nombre,

                MontoSolicitado = p.MontoSolicitado,

                PlazoMeses = p.PlazoMeses,

                TasaInteresAnual = p.TasaInteresAnual,

                Estado = p.Estado,

                FechaSolicitud = p.FechaSolicitud
            })
            .ToListAsync();
    }

    // ==========================================
    // 6. PRÉSTAMOS POR TIPO
    // ==========================================

    public async Task<List<PrestamosPorTipoDTO>>
        ObtenerPrestamosPorTipoAsync()
    {
        var tipos = await _context.TiposPrestamo
            .AsNoTracking()
            .Select(t => new
            {
                t.Id,
                t.Nombre
            })
            .ToListAsync();

        var prestamos = await _context.Prestamos
            .AsNoTracking()
            .Select(p => new
            {
                p.TipoPrestamoId,
                p.Estado,
                p.MontoSolicitado
            })
            .ToListAsync();

        int totalPrestamos = prestamos.Count;

        var resultado = new List<PrestamosPorTipoDTO>();

        foreach (var tipo in tipos)
        {
            var prestamosTipo = prestamos
                .Where(p => p.TipoPrestamoId == tipo.Id)
                .ToList();

            var aprobados = prestamosTipo
                .Where(p =>
                    p.Estado == "Aprobado" ||
                    p.Estado == "En pago" ||
                    p.Estado == "Finalizado")
                .ToList();

            resultado.Add(new PrestamosPorTipoDTO
            {
                TipoPrestamoId = tipo.Id,

                NombreTipoPrestamo = tipo.Nombre,

                CantidadPrestamos = prestamosTipo.Count,

                CantidadAprobados = aprobados.Count,

                CantidadPendientes = prestamosTipo.Count(
                    p => p.Estado == "Pendiente"),

                CantidadRechazados = prestamosTipo.Count(
                    p => p.Estado == "Rechazado"),

                MontoTotalSolicitado = prestamosTipo.Sum(
                    p => p.MontoSolicitado),

                MontoTotalAprobado = aprobados.Sum(
                    p => p.MontoSolicitado),

                Porcentaje = totalPrestamos == 0
                    ? 0
                    : Math.Round(
                        (decimal)prestamosTipo.Count /
                        totalPrestamos * 100, 2)
            });
        }

        return resultado
            .OrderByDescending(t => t.CantidadPrestamos)
            .ThenBy(t => t.NombreTipoPrestamo)
            .ToList();
    }
}