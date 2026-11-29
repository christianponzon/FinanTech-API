using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class CuotaService
{
    private readonly ApplicationDbContext _context;

    public CuotaService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Obtener la fecha actual de Perú
    private static DateTime ObtenerFechaActual()
    {
        return DateTime.UtcNow.AddHours(-5).Date;
    }

    // Calcular saldo pendiente
    private static decimal CalcularSaldo(Cuota cuota)
    {
        return Math.Max(0m, cuota.Monto - cuota.MontoPagado);
    }

    // Determinar el estado actual de la cuota
    private static string ObtenerEstado(Cuota cuota)
    {
        if (CalcularSaldo(cuota) <= 0)
        {
            return "Pagada";
        }

        if (cuota.FechaVencimiento.Date < ObtenerFechaActual())
        {
            return "Vencida";
        }

        if (cuota.MontoPagado > 0)
        {
            return "Parcial";
        }

        return "Pendiente";
    }

    // Calcular días de vencimiento
    private static int CalcularDiasVencidos(Cuota cuota)
    {
        if (ObtenerEstado(cuota) != "Vencida")
        {
            return 0;
        }

        return Math.Max(0,
            (ObtenerFechaActual() -
            cuota.FechaVencimiento.Date).Days);
    }

    // Convertir entidad a DTO
    private static CuotaDTO ConvertirDTO(Cuota cuota)
    {
        return new CuotaDTO
        {
            Id = cuota.Id,
            PrestamoId = cuota.PrestamoId,
            NumeroCuota = cuota.NumeroCuota,
            Monto = cuota.Monto,
            MontoPagado = cuota.MontoPagado,
            SaldoPendiente = CalcularSaldo(cuota),
            FechaVencimiento = cuota.FechaVencimiento,
            FechaPago = cuota.FechaPago,
            Estado = ObtenerEstado(cuota),
            DiasVencidos = CalcularDiasVencidos(cuota)
        };
    }

    // Convertir entidad a DTO detallado
    private static CuotaDetalleDTO ConvertirDetalleDTO(Cuota cuota)
    {
        return new CuotaDetalleDTO
        {
            Id = cuota.Id,
            PrestamoId = cuota.PrestamoId,
            NumeroCuota = cuota.NumeroCuota,
            Monto = cuota.Monto,
            MontoPagado = cuota.MontoPagado,
            SaldoPendiente = CalcularSaldo(cuota),
            FechaVencimiento = cuota.FechaVencimiento,
            FechaPago = cuota.FechaPago,
            Estado = ObtenerEstado(cuota),
            DiasVencidos = CalcularDiasVencidos(cuota),

            UsuarioId = cuota.Prestamo.UsuarioId,

            Cliente = cuota.Prestamo.Usuario.Nombres + " " +
                      cuota.Prestamo.Usuario.Apellidos,

            TipoPrestamo = cuota.Prestamo.TipoPrestamo.Nombre,

            MontoPrestamo = cuota.Prestamo.MontoSolicitado,
            PlazoMeses = cuota.Prestamo.PlazoMeses,
            EstadoPrestamo = cuota.Prestamo.Estado
        };
    }

    // Consulta base con relaciones
    private IQueryable<Cuota> ConsultaBase()
    {
        return _context.Cuotas
            .AsNoTracking()
            .Include(c => c.Prestamo)
                .ThenInclude(p => p.Usuario)
            .Include(c => c.Prestamo)
                .ThenInclude(p => p.TipoPrestamo);
    }

    // Listar todas las cuotas (Administrador)
    public async Task<List<CuotaDetalleDTO>> ListarAsync()
    {
        var cuotas = await ConsultaBase()
            .OrderBy(c => c.FechaVencimiento)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return cuotas
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Obtener cuota por ID
    public async Task<CuotaDetalleDTO?> ObtenerPorIdAsync(
        int id,
        int usuarioId,
        bool esAdministrador)
    {
        var consulta = ConsultaBase()
            .Where(c => c.Id == id);

        if (!esAdministrador)
        {
            consulta = consulta.Where(
                c => c.Prestamo.UsuarioId == usuarioId);
        }

        var cuota = await consulta.FirstOrDefaultAsync();

        return cuota == null
            ? null
            : ConvertirDetalleDTO(cuota);
    }

    // Listar cuotas del cliente autenticado
    public async Task<List<CuotaDetalleDTO>> MisCuotasAsync(
        int usuarioId)
    {
        var cuotas = await ConsultaBase()
            .Where(c => c.Prestamo.UsuarioId == usuarioId)
            .OrderBy(c => c.FechaVencimiento)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return cuotas
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Listar cuotas pendientes y parciales no vencidas
    public async Task<List<CuotaDetalleDTO>> PendientesAsync(
        int usuarioId,
        bool esAdministrador)
    {
        DateTime hoy = ObtenerFechaActual();

        var consulta = ConsultaBase()
            .Where(c =>
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento >= hoy);

        if (!esAdministrador)
        {
            consulta = consulta.Where(
                c => c.Prestamo.UsuarioId == usuarioId);
        }

        var cuotas = await consulta
            .OrderBy(c => c.FechaVencimiento)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return cuotas
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Listar cuotas vencidas
    public async Task<List<CuotaDetalleDTO>> VencidasAsync(
        int usuarioId,
        bool esAdministrador)
    {
        DateTime hoy = ObtenerFechaActual();

        var consulta = ConsultaBase()
            .Where(c =>
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento < hoy);

        if (!esAdministrador)
        {
            consulta = consulta.Where(
                c => c.Prestamo.UsuarioId == usuarioId);
        }

        var cuotas = await consulta
            .OrderBy(c => c.FechaVencimiento)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return cuotas
            .Select(ConvertirDetalleDTO)
            .ToList();
    }

    // Obtener cronograma completo de un préstamo
    public async Task<CronogramaDTO?> ObtenerCronogramaAsync(
        int prestamoId,
        int usuarioId,
        bool esAdministrador)
    {
        var consulta = _context.Prestamos
            .AsNoTracking()
            .Include(p => p.Usuario)
            .Include(p => p.TipoPrestamo)
            .Include(p => p.Cuotas)
            .Where(p => p.Id == prestamoId);

        if (!esAdministrador)
        {
            consulta = consulta.Where(
                p => p.UsuarioId == usuarioId);
        }

        var prestamo = await consulta.FirstOrDefaultAsync();

        if (prestamo == null)
        {
            return null;
        }

        var cuotas = prestamo.Cuotas
            .OrderBy(c => c.NumeroCuota)
            .Select(ConvertirDTO)
            .ToList();

        decimal montoTotal = cuotas.Sum(c => c.Monto);

        decimal totalPagado = cuotas.Sum(c => c.MontoPagado);

        decimal saldoPendiente = cuotas.Sum(
            c => c.SaldoPendiente);

        decimal porcentajePagado = montoTotal > 0
            ? Math.Round(
                totalPagado / montoTotal * 100m, 2)
            : 0m;

        DateTime? proximoVencimiento = cuotas
            .Where(c =>
                c.SaldoPendiente > 0 &&
                c.FechaVencimiento.Date >= ObtenerFechaActual())
            .OrderBy(c => c.FechaVencimiento)
            .Select(c => (DateTime?)c.FechaVencimiento)
            .FirstOrDefault();

        return new CronogramaDTO
        {
            PrestamoId = prestamo.Id,
            UsuarioId = prestamo.UsuarioId,

            Cliente = prestamo.Usuario.Nombres + " " +
                      prestamo.Usuario.Apellidos,

            TipoPrestamo = prestamo.TipoPrestamo.Nombre,

            MontoSolicitado = prestamo.MontoSolicitado,
            TasaInteresAnual = prestamo.TasaInteresAnual,

            MontoTotal = montoTotal,
            TotalPagado = totalPagado,
            SaldoPendiente = saldoPendiente,

            TotalCuotas = cuotas.Count,

            CuotasPagadas = cuotas.Count(
                c => c.Estado == "Pagada"),

            CuotasPendientes = cuotas.Count(
                c => c.Estado == "Pendiente"),

            CuotasParciales = cuotas.Count(
                c => c.Estado == "Parcial"),

            CuotasVencidas = cuotas.Count(
                c => c.Estado == "Vencida"),

            PorcentajePagado = porcentajePagado,

            EstadoPrestamo = prestamo.Estado,

            ProximoVencimiento = proximoVencimiento,

            Cuotas = cuotas
        };
    }
}