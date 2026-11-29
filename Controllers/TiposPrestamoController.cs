using FinanTech.Api.DTOs;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TiposPrestamoController : ControllerBase
{
    private readonly TipoPrestamoService _tipoPrestamoService;

    public TiposPrestamoController(
        TipoPrestamoService tipoPrestamoService)
    {
        _tipoPrestamoService = tipoPrestamoService;
    }

    // GET: api/TiposPrestamo
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar()
    {
        var tipos = await _tipoPrestamoService.ListarAsync();

        return Ok(tipos);
    }

    // GET: api/TiposPrestamo/1
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Administrador,Cliente")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var tipo = await _tipoPrestamoService
            .ObtenerPorIdAsync(id);

        if (tipo == null ||
            (!tipo.Activo && !User.IsInRole("Administrador")))
        {
            return NotFound(new
            {
                mensaje = "Tipo de préstamo no encontrado."
            });
        }

        return Ok(tipo);
    }

    // GET: api/TiposPrestamo/activos
    [HttpGet("activos")]
    [Authorize(Roles = "Administrador,Cliente")]
    public async Task<IActionResult> ListarActivos()
    {
        var tipos = await _tipoPrestamoService
            .ListarActivosAsync();

        return Ok(tipos);
    }

    // POST: api/TiposPrestamo
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Crear(
        [FromBody] CrearTipoPrestamoDTO dto)
    {
        var resultado = await _tipoPrestamoService
            .CrearAsync(dto);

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

    // PUT: api/TiposPrestamo/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarTipoPrestamoDTO dto)
    {
        var resultado = await _tipoPrestamoService
            .ActualizarAsync(id, dto);

        if (!resultado.Exito)
        {
            if (resultado.Mensaje ==
                "Tipo de préstamo no encontrado.")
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

    // PATCH: api/TiposPrestamo/1/estado
    [HttpPatch("{id:int}/estado")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoTipoPrestamoDTO dto)
    {
        if (!dto.Activo.HasValue)
        {
            return BadRequest(new
            {
                mensaje = "El estado es obligatorio."
            });
        }

        var resultado = await _tipoPrestamoService
            .CambiarEstadoAsync(id, dto.Activo.Value);

        if (!resultado.Exito)
        {
            if (resultado.Mensaje ==
                "Tipo de préstamo no encontrado.")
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