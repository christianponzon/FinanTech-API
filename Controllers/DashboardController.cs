using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // ==========================================
    // 1. RESUMEN GENERAL
    // ==========================================

    [HttpGet("resumen")]
    public async Task<IActionResult> ObtenerResumen()
    {
        var resultado = await _dashboardService
            .ObtenerResumenAsync();

        return Ok(resultado);
    }

    // ==========================================
    // 2. INGRESOS MENSUALES
    // ==========================================

    [HttpGet("ingresos-mensuales")]
    public async Task<IActionResult> ObtenerIngresosMensuales(
        [FromQuery] int meses = 6)
    {
        if (meses < 1 || meses > 24)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad de meses debe estar entre 1 y 24."
            });
        }

        var resultado = await _dashboardService
            .ObtenerIngresosMensualesAsync(meses);

        return Ok(resultado);
    }

    // ==========================================
    // 3. PRÉSTAMOS POR ESTADO
    // ==========================================

    [HttpGet("prestamos-por-estado")]
    public async Task<IActionResult> ObtenerPrestamosPorEstado()
    {
        var resultado = await _dashboardService
            .ObtenerPrestamosPorEstadoAsync();

        return Ok(resultado);
    }

    // ==========================================
    // 4. ÚLTIMOS PAGOS
    // ==========================================

    [HttpGet("ultimos-pagos")]
    public async Task<IActionResult> ObtenerUltimosPagos(
        [FromQuery] int cantidad = 10)
    {
        if (cantidad < 1 || cantidad > 100)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad debe estar entre 1 y 100."
            });
        }

        var resultado = await _dashboardService
            .ObtenerUltimosPagosAsync(cantidad);

        return Ok(resultado);
    }

    // ==========================================
    // 5. ÚLTIMAS SOLICITUDES
    // ==========================================

    [HttpGet("ultimas-solicitudes")]
    public async Task<IActionResult> ObtenerUltimasSolicitudes(
        [FromQuery] int cantidad = 10)
    {
        if (cantidad < 1 || cantidad > 100)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad debe estar entre 1 y 100."
            });
        }

        var resultado = await _dashboardService
            .ObtenerUltimasSolicitudesAsync(cantidad);

        return Ok(resultado);
    }

    // ==========================================
    // 6. PRÉSTAMOS POR TIPO
    // ==========================================

    [HttpGet("prestamos-por-tipo")]
    public async Task<IActionResult> ObtenerPrestamosPorTipo()
    {
        var resultado = await _dashboardService
            .ObtenerPrestamosPorTipoAsync();

        return Ok(resultado);
    }
}