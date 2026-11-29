using FinanTech.Api.DTOs;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsuariosController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    // GET: api/usuarios
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var usuarios = await _usuarioService.ListarAsync();

        return Ok(usuarios);
    }

    // GET: api/usuarios/2
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var usuario = await _usuarioService
            .ObtenerPorIdAsync(id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        return Ok(usuario);
    }

    // GET: api/usuarios/buscar?termino=Carlos
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string? termino)
    {
        var usuarios = await _usuarioService
            .BuscarAsync(termino);

        return Ok(usuarios);
    }

    // PUT: api/usuarios/2
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarUsuarioDTO dto)
    {
        var resultado = await _usuarioService
            .ActualizarAsync(id, dto);

        if (!resultado.Exito)
        {
            if (resultado.Mensaje == "Usuario no encontrado.")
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

    // PATCH: api/usuarios/2/estado
    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoUsuarioDTO dto)
    {
        if (!dto.Activo.HasValue)
        {
            return BadRequest(new
            {
                mensaje = "El estado es obligatorio."
            });
        }

        var resultado = await _usuarioService
            .CambiarEstadoAsync(id, dto.Activo.Value);

        if (!resultado.Exito)
        {
            if (resultado.Mensaje == "Usuario no encontrado.")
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