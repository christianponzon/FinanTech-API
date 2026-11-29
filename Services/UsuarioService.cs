using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class UsuarioService
{
    private readonly ApplicationDbContext _context;

    public UsuarioService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Convertir usuario a DTO
    private static UsuarioListadoDTO ConvertirDTO(Usuario usuario)
    {
        return new UsuarioListadoDTO
        {
            Id = usuario.Id,
            Nombres = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            Dni = usuario.Dni,
            Correo = usuario.Correo,
            Telefono = usuario.Telefono,
            Rol = usuario.Rol.Nombre,
            Activo = usuario.Estado,
            FechaRegistro = usuario.FechaRegistro
        };
    }

    // Listar todos los usuarios
    public async Task<List<UsuarioListadoDTO>> ListarAsync()
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .OrderByDescending(u => u.FechaRegistro)
            .ToListAsync();

        return usuarios.Select(ConvertirDTO).ToList();
    }

    // Consultar usuario por ID
    public async Task<UsuarioListadoDTO?> ObtenerPorIdAsync(int id)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == id);

        return usuario == null
            ? null
            : ConvertirDTO(usuario);
    }

    // Buscar usuarios
    public async Task<List<UsuarioListadoDTO>> BuscarAsync(
        string? termino)
    {
        termino = termino?.Trim() ?? string.Empty;

        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .Where(u =>
                u.Nombres.Contains(termino) ||
                u.Apellidos.Contains(termino) ||
                u.Dni.Contains(termino) ||
                u.Correo.Contains(termino))
            .OrderBy(u => u.Nombres)
            .ToListAsync();

        return usuarios.Select(ConvertirDTO).ToList();
    }

    // Actualizar datos del usuario
    public async Task<(bool Exito, string Mensaje)> ActualizarAsync(
        int id,
        ActualizarUsuarioDTO dto)
    {
        var usuario = await _context.Usuarios
            .FindAsync(id);

        if (usuario == null)
        {
            return (false, "Usuario no encontrado.");
        }

        string correo = dto.Correo.Trim().ToLowerInvariant();
        string dni = dto.Dni.Trim();

        bool correoExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.Correo == correo &&
                u.Id != id);

        if (correoExiste)
        {
            return (false, "El correo ya está registrado.");
        }

        bool dniExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.Dni == dni &&
                u.Id != id);

        if (dniExiste)
        {
            return (false, "El DNI ya está registrado.");
        }

        usuario.Nombres = dto.Nombres.Trim();
        usuario.Apellidos = dto.Apellidos.Trim();
        usuario.Dni = dni;
        usuario.Correo = correo;
        usuario.Telefono = dto.Telefono.Trim();

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (false, "No se pudieron actualizar los datos.");
        }

        return (true, "Usuario actualizado correctamente.");
    }

    // Activar o desactivar usuario
    public async Task<(bool Exito, string Mensaje)> CambiarEstadoAsync(
        int id,
        bool activo)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario == null)
        {
            return (false, "Usuario no encontrado.");
        }

        if (usuario.Rol.Nombre == "Administrador" && !activo)
        {
            return (false,
                "No se puede desactivar una cuenta de administrador.");
        }

        // Actualizar estado e invalidar sesiones anteriores
if (usuario.Estado != activo)
{
    usuario.Estado = activo;
    usuario.VersionToken++;
}

        await _context.SaveChangesAsync();

        return (true, activo
            ? "Usuario activado correctamente."
            : "Usuario desactivado correctamente.");
    }
}