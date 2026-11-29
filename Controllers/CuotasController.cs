using System.Security.Claims;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador,Cliente")]
public class CuotasController : ControllerBase
{
    private readonly CuotaService _cuotaService;

    public CuotasController(CuotaService cuotaService)
    {
        _cuotaService = cuotaService;
    }

    // Obtener ID del usuario autenticado
    private int ObtenerUsuarioId()
    {
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(usuarioId, out int id)
            ? id
            : 0;
    }

    // GET: api/Cuotas
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar()
    {
        var cuotas = await _cuotaService.ListarAsync();

        return Ok(cuotas);
    }

    // GET: api/Cuotas/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var cuota = await _cuotaService.ObtenerPorIdAsync(
            id,
            usuarioId,
            esAdministrador);

        if (cuota == null)
        {
            return NotFound(new
            {
                mensaje = "Cuota no encontrada."
            });
        }

        return Ok(cuota);
    }

    // GET: api/Cuotas/prestamo/1
    [HttpGet("prestamo/{prestamoId:int}")]
    public async Task<IActionResult> ObtenerCronograma(
        int prestamoId)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var cronograma =
            await _cuotaService.ObtenerCronogramaAsync(
                prestamoId,
                usuarioId,
                esAdministrador);

        if (cronograma == null)
        {
            return NotFound(new
            {
                mensaje = "Préstamo no encontrado."
            });
        }

        return Ok(cronograma);
    }

    // GET: api/Cuotas/mis-cuotas
    [HttpGet("mis-cuotas")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> MisCuotas()
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        var cuotas = await _cuotaService.MisCuotasAsync(
            usuarioId);

        return Ok(cuotas);
    }

    // GET: api/Cuotas/pendientes
    [HttpGet("pendientes")]
    public async Task<IActionResult> Pendientes()
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var cuotas = await _cuotaService.PendientesAsync(
            usuarioId,
            esAdministrador);

        return Ok(cuotas);
    }

    // GET: api/Cuotas/vencidas
    [HttpGet("vencidas")]
    public async Task<IActionResult> Vencidas()
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var cuotas = await _cuotaService.VencidasAsync(
            usuarioId,
            esAdministrador);

        return Ok(cuotas);
    }
}