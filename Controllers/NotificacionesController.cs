using System.Security.Claims;
using FinanTech.Api.Data;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador,Cliente")]
public class NotificacionesController : ControllerBase
{
    private readonly NotificacionService _notificacionService;

    private readonly ApplicationDbContext _context;

    public NotificacionesController(
        NotificacionService notificacionService,
        ApplicationDbContext context)
    {
        _notificacionService = notificacionService;
        _context = context;
    }

    // Obtener el usuario autenticado y verificar su estado
    private async Task<int> ObtenerUsuarioIdAsync()
    {
        var usuarioId = User
            .FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!int.TryParse(usuarioId, out var id)
            || id <= 0)
        {
            return 0;
        }

        var usuarioActivo = await _context.Usuarios
            .AsNoTracking()
            .AnyAsync(u => u.Id == id && u.Estado);

        return usuarioActivo ? id : 0;
    }

    // GET: api/Notificaciones
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 10,
        [FromQuery] bool? leida = null)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        if (pagina < 1 || pagina > 1000000)
        {
            return BadRequest(new
            {
                mensaje = "El número de página debe estar entre 1 y 1000000."
            });
        }

        if (tamanoPagina < 1 || tamanoPagina > 100)
        {
            return BadRequest(new
            {
                mensaje = "El tamaño de página debe estar entre 1 y 100."
            });
        }

        var resultado = await _notificacionService
            .ListarAsync(
                usuarioId,
                pagina,
                tamanoPagina,
                leida);

        return Ok(resultado);
    }

    // GET: api/Notificaciones/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var notificacion = await _notificacionService
            .ObtenerPorIdAsync(id, usuarioId);

        if (notificacion == null)
        {
            return NotFound(new
            {
                mensaje = "Notificación no encontrada."
            });
        }

        return Ok(notificacion);
    }

    // GET: api/Notificaciones/resumen
    [HttpGet("resumen")]
    public async Task<IActionResult> ObtenerResumen()
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var resumen = await _notificacionService
            .ObtenerResumenAsync(usuarioId);

        return Ok(resumen);
    }

    // GET: api/Notificaciones/no-leidas
    [HttpGet("no-leidas")]
    public async Task<IActionResult> ContarNoLeidas()
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var cantidad = await _notificacionService
            .ContarNoLeidasAsync(usuarioId);

        return Ok(new
        {
            cantidad
        });
    }

    // PATCH: api/Notificaciones/5/leer
    [HttpPatch("{id:int}/leer")]
    public async Task<IActionResult> MarcarLeida(int id)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var resultado = await _notificacionService
            .MarcarLeidaAsync(id, usuarioId);

        if (!resultado)
        {
            return NotFound(new
            {
                mensaje = "Notificación no encontrada."
            });
        }

        return Ok(new
        {
            mensaje = "Notificación marcada como leída."
        });
    }

    // PATCH: api/Notificaciones/leer-todas
    [HttpPatch("leer-todas")]
    public async Task<IActionResult> MarcarTodasLeidas()
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var cantidad = await _notificacionService
            .MarcarTodasLeidasAsync(usuarioId);

        return Ok(new
        {
            mensaje = "Notificaciones marcadas como leídas.",
            cantidad
        });
    }

    // DELETE: api/Notificaciones/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var usuarioId = await ObtenerUsuarioIdAsync();

        if (usuarioId <= 0)
            return Unauthorized();

        var resultado = await _notificacionService
            .EliminarAsync(id, usuarioId);

        if (!resultado)
        {
            return NotFound(new
            {
                mensaje = "Notificación no encontrada."
            });
        }

        return Ok(new
        {
            mensaje = "Notificación eliminada correctamente."
        });
    }
}