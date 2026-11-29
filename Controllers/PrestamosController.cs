using System.Security.Claims;
using FinanTech.Api.DTOs;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrestamosController : ControllerBase
{
    private readonly PrestamoService _prestamoService;

    public PrestamosController(PrestamoService prestamoService)
    {
        _prestamoService = prestamoService;
    }

    // Obtener ID del usuario autenticado
    private int ObtenerUsuarioId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        return int.TryParse(claim, out int id) ? id : 0;
    }

    // POST: api/Prestamos
    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Solicitar(
        [FromBody] SolicitarPrestamoDTO dto)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al usuario."
            });
        }

        var resultado = await _prestamoService
            .SolicitarAsync(usuarioId, dto);

        if (!resultado.Exito)
        {
            return BadRequest(new
            {
                mensaje = resultado.Mensaje
            });
        }

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = resultado.Datos!.Id },
            new
            {
                mensaje = resultado.Mensaje,
                datos = resultado.Datos
            });
    }

    // GET: api/Prestamos/mis-prestamos
    [HttpGet("mis-prestamos")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> MisPrestamos()
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al usuario."
            });
        }

        var prestamos = await _prestamoService
            .MisPrestamosAsync(usuarioId);

        return Ok(prestamos);
    }

    // GET: api/Prestamos/1
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Administrador,Cliente")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al usuario."
            });
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var prestamo = await _prestamoService
            .ObtenerPorIdAsync(
                id,
                usuarioId,
                esAdministrador);

        if (prestamo == null)
        {
            return NotFound(new
            {
                mensaje = "Préstamo no encontrado."
            });
        }

        return Ok(prestamo);
    }

    // GET: api/Prestamos
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar()
    {
        var prestamos = await _prestamoService
            .ListarAsync();

        return Ok(prestamos);
    }

    // GET: api/Prestamos/filtrar?estado=Pendiente
    [HttpGet("filtrar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Filtrar(
        [FromQuery] string? estado)
    {
        string[] estadosValidos =
        {
            "Pendiente",
            "Aprobado",
            "Rechazado",
            "En pago",
            "Finalizado"
        };

        if (!string.IsNullOrWhiteSpace(estado) &&
            !estadosValidos.Contains(
                estado.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                mensaje = "El estado ingresado no es válido.",
                estadosPermitidos = estadosValidos
            });
        }

        var prestamos = await _prestamoService
            .FiltrarAsync(estado);

        return Ok(prestamos);
    }

    // PATCH: api/Prestamos/1/aprobar
    [HttpPatch("{id:int}/aprobar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Aprobar(
    int id,
    [FromBody] AprobarPrestamoDTO dto)
{
    var resultado = await _prestamoService
        .AprobarAsync(id, dto);

    if (!resultado.Exito)
    {
        if (resultado.Mensaje == "Préstamo no encontrado.")
        {
            return NotFound(new
            {
                mensaje = resultado.Mensaje
            });
        }

        return BadRequest(new
        {
            mensaje = resultado.Mensaje
        });
    }

    return Ok(new
    {
        mensaje = resultado.Mensaje
    });
    }

    // PATCH: api/Prestamos/1/rechazar
    [HttpPatch("{id:int}/rechazar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Rechazar(
    int id,
    [FromBody] RechazarPrestamoDTO dto)
{
    var resultado = await _prestamoService
        .RechazarAsync(id, dto);

    if (!resultado.Exito)
    {
        if (resultado.Mensaje == "Préstamo no encontrado.")
        {
            return NotFound(new
            {
                mensaje = resultado.Mensaje
            });
        }

        return BadRequest(new
        {
            mensaje = resultado.Mensaje
        });
    }

    return Ok(new
    {
        mensaje = resultado.Mensaje
    });
}
}