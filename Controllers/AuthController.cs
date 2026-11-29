using System.Security.Claims;
using FinanTech.Api.DTOs;
using FinanTech.Api.Services;
using FinanTech.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ApplicationDbContext _context;
    private readonly RecuperacionPasswordService _recuperacionService;

    public AuthController(
        AuthService authService,
        ApplicationDbContext context,
        RecuperacionPasswordService recuperacionService)
    {
        _authService = authService;
        _context = context;
        _recuperacionService = recuperacionService;
    }

    // Registrar cliente
    [HttpPost("registro")]
    [AllowAnonymous]
    public async Task<IActionResult> Registrar(
        RegistroDTO dto)
    {
        try
        {
            var respuesta = await _authService
                .RegistrarAsync(dto);

            return StatusCode(201, respuesta);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                mensaje = "No se pudo completar el registro."
            });
        }
    }

    // Iniciar sesión
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var respuesta = await _authService.LoginAsync(dto);

        if (respuesta == null)
        {
            return Unauthorized(new
            {
                mensaje = "Credenciales incorrectas o cuenta inactiva."
            });
        }

        return Ok(respuesta);
    }

    // Consultar perfil
    [HttpGet("perfil")]
    [Authorize]
    public async Task<IActionResult> Perfil()
    {
        var claim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out int usuarioId))
        {
            return Unauthorized();
        }

        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .Where(u => u.Id == usuarioId && u.Estado)
            .Select(u => new
            {
                u.Id,
                u.Nombres,
                u.Apellidos,
                u.Dni,
                u.Correo,
                u.Telefono,
                Rol = u.Rol.Nombre,
                u.FechaRegistro
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
        {
            return Unauthorized();
        }

        return Ok(usuario);
    }

    // Solicitar recuperación de contraseña
    [HttpPost("recuperar-password")]
    [AllowAnonymous]
    public async Task<IActionResult> RecuperarPassword(
        RecuperarPasswordDTO dto)
    {
        try
        {
            await _recuperacionService.RecuperarAsync(dto);

            return Ok(new
            {
                mensaje = "Si el correo está registrado, se enviará un código de recuperación."
            });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(503, new
            {
                mensaje = "El servicio de recuperación no está disponible."
            });
        }
    }

    // Verificar código de recuperación
    [HttpPost("verificar-codigo")]
    [AllowAnonymous]
    public async Task<IActionResult> VerificarCodigo(
        VerificarCodigoDTO dto)
    {
        var valido = await _recuperacionService
            .VerificarAsync(dto);

        if (!valido)
        {
            return BadRequest(new
            {
                mensaje = "El código es incorrecto, ha expirado o ya fue utilizado."
            });
        }

        return Ok(new
        {
            mensaje = "Código verificado correctamente."
        });
    }

    // Restablecer contraseña
    [HttpPost("restablecer-password")]
    [AllowAnonymous]
    public async Task<IActionResult> RestablecerPassword(
        RestablecerPasswordDTO dto)
    {
        var resultado = await _recuperacionService
            .RestablecerAsync(dto);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "No se pudo restablecer la contraseña. Verifique los datos y el código."
            });
        }

        return Ok(new
        {
            mensaje = "Contraseña actualizada correctamente."
        });
    }
}