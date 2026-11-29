using System.Security.Claims;
using FinanTech.Api.Data;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Cliente")]
public class DashboardClienteController : ControllerBase
{
    private readonly DashboardClienteService _dashboardService;
    private readonly ApplicationDbContext _context;

    public DashboardClienteController(
        DashboardClienteService dashboardService,
        ApplicationDbContext context)
    {
        _dashboardService = dashboardService;
        _context = context;
    }

    // ==========================================
    // IDENTIFICAR Y VALIDAR AL CLIENTE
    // ==========================================

    private async Task<int> ObtenerUsuarioIdAsync()
    {
        var claim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!int.TryParse(claim, out int usuarioId)
            || usuarioId <= 0)
        {
            return 0;
        }

        var usuarioValido = await _context.Usuarios
            .AsNoTracking()
            .AnyAsync(u =>
                u.Id == usuarioId &&
                u.Estado &&
                u.Rol.Nombre == "Cliente");

        return usuarioValido ? usuarioId : 0;
    }

    // ==========================================
    // 1. RESUMEN GENERAL
    // ==========================================

    [HttpGet("resumen")]
    public async Task<IActionResult> ObtenerResumen()
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var resultado = await _dashboardService
            .ObtenerResumenAsync(usuarioId);

        if (resultado == null)
            return Unauthorized();

        return Ok(resultado);
    }

    // ==========================================
    // 2. PRESTAMOS ACTIVOS
    // ==========================================

    [HttpGet("prestamos-activos")]
    public async Task<IActionResult> ObtenerPrestamosActivos()
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var resultado = await _dashboardService
            .ObtenerPrestamosActivosAsync(usuarioId);

        return Ok(resultado);
    }

    // ==========================================
    // 3. PROXIMAS CUOTAS
    // ==========================================

    [HttpGet("proximas-cuotas")]
    public async Task<IActionResult> ObtenerProximasCuotas(
        [FromQuery] int cantidad = 5)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        if (cantidad < 1 || cantidad > 100)
        {
            return BadRequest(new
            {
                mensaje =
                    "La cantidad debe estar entre 1 y 100."
            });
        }

        var resultado = await _dashboardService
            .ObtenerProximasCuotasAsync(
                usuarioId,
                cantidad);

        return Ok(resultado);
    }

    // ==========================================
    // 4. ULTIMOS PAGOS
    // ==========================================

    [HttpGet("ultimos-pagos")]
    public async Task<IActionResult> ObtenerUltimosPagos(
        [FromQuery] int cantidad = 10)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        if (cantidad < 1 || cantidad > 100)
        {
            return BadRequest(new
            {
                mensaje =
                    "La cantidad debe estar entre 1 y 100."
            });
        }

        var resultado = await _dashboardService
            .ObtenerUltimosPagosAsync(
                usuarioId,
                cantidad);

        return Ok(resultado);
    }

    // ==========================================
    // 5. HISTORIAL MENSUAL DE PAGOS
    // ==========================================

    [HttpGet("historial-pagos")]
    public async Task<IActionResult> ObtenerHistorialPagos(
        [FromQuery] int meses = 6)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        if (meses < 1 || meses > 24)
        {
            return BadRequest(new
            {
                mensaje =
                    "La cantidad de meses debe estar entre 1 y 24."
            });
        }

        var resultado = await _dashboardService
            .ObtenerHistorialPagosAsync(
                usuarioId,
                meses);

        return Ok(resultado);
    }

    // ==========================================
    // 6. PRESTAMOS POR ESTADO
    // ==========================================

    [HttpGet("prestamos-por-estado")]
    public async Task<IActionResult> ObtenerPrestamosPorEstado()
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var resultado = await _dashboardService
            .ObtenerPrestamosPorEstadoAsync(usuarioId);

        return Ok(resultado);
    }
}