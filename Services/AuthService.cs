using System.Text;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class AuthService
{
    private readonly ApplicationDbContext _context;
    private readonly JwtService _jwtService;

    public AuthService(
        ApplicationDbContext context,
        JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    // Registrar cliente
    public async Task<AuthRespuestaDTO> RegistrarAsync(
        RegistroDTO dto)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();

        if (await _context.Usuarios.AnyAsync(
            u => u.Correo == correo))
        {
            throw new InvalidOperationException(
                "El correo ya se encuentra registrado.");
        }

        if (await _context.Usuarios.AnyAsync(
            u => u.Dni == dto.Dni))
        {
            throw new InvalidOperationException(
                "El DNI ya se encuentra registrado.");
        }

        if (Encoding.UTF8.GetByteCount(dto.Password) > 72)
        {
            throw new InvalidOperationException(
                "La contraseña supera el límite permitido.");
        }

        var rol = await _context.Roles.FirstAsync(
            r => r.Nombre == "Cliente");

        var usuario = new Usuario
        {
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Dni = dto.Dni,
            Correo = correo,
            Telefono = dto.Telefono,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                dto.Password),
            RolId = rol.Id,
            Rol = rol,
            Estado = true,
            FechaRegistro = DateTime.UtcNow
        };

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return GenerarRespuesta(usuario);
    }

    // Iniciar sesión
    public async Task<AuthRespuestaDTO?> LoginAsync(
        LoginDTO dto)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();

        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Correo == correo);

        if (usuario == null || !usuario.Estado)
        {
            return null;
        }

        if (Encoding.UTF8.GetByteCount(dto.Password) > 72)
        {
            return null;
        }

        bool passwordValido = BCrypt.Net.BCrypt.Verify(
            dto.Password,
            usuario.PasswordHash);

        if (!passwordValido)
        {
            return null;
        }

        return GenerarRespuesta(usuario);
    }

    // Generar respuesta de autenticación
    private AuthRespuestaDTO GenerarRespuesta(
        Usuario usuario)
    {
        return new AuthRespuestaDTO
        {
            Id = usuario.Id,
            Nombres = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            Correo = usuario.Correo,
            Rol = usuario.Rol.Nombre,
            Token = _jwtService.GenerarToken(usuario)
        };
    }
}