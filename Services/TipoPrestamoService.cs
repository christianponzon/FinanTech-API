using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class TipoPrestamoService
{
    private readonly ApplicationDbContext _context;

    public TipoPrestamoService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Convertir modelo a DTO
    private static TipoPrestamoDTO ConvertirDTO(TipoPrestamo tipo)
    {
        return new TipoPrestamoDTO
        {
            Id = tipo.Id,
            Nombre = tipo.Nombre,
            Descripcion = tipo.Descripcion,
            TasaInteresAnual = tipo.TasaInteresAnual,
            MontoMinimo = tipo.MontoMinimo,
            MontoMaximo = tipo.MontoMaximo,
            PlazoMaximoMeses = tipo.PlazoMaximoMeses,
            Activo = tipo.Estado
        };
    }

    // Listar todos los tipos de préstamos
    public async Task<List<TipoPrestamoDTO>> ListarAsync()
    {
        var tipos = await _context.TiposPrestamo
            .AsNoTracking()
            .OrderBy(t => t.Nombre)
            .ToListAsync();

        return tipos.Select(ConvertirDTO).ToList();
    }

    // Consultar tipo de préstamo por ID
    public async Task<TipoPrestamoDTO?> ObtenerPorIdAsync(int id)
    {
        var tipo = await _context.TiposPrestamo
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        return tipo == null
            ? null
            : ConvertirDTO(tipo);
    }

    // Listar únicamente los tipos activos
    public async Task<List<TipoPrestamoDTO>> ListarActivosAsync()
    {
        var tipos = await _context.TiposPrestamo
            .AsNoTracking()
            .Where(t => t.Estado)
            .OrderBy(t => t.Nombre)
            .ToListAsync();

        return tipos.Select(ConvertirDTO).ToList();
    }

    // Crear un tipo de préstamo
    public async Task<(bool Exito, string Mensaje,
        TipoPrestamoDTO? Datos)> CrearAsync(
        CrearTipoPrestamoDTO dto)
    {
        string nombre = dto.Nombre.Trim();

        bool existe = await _context.TiposPrestamo
            .AnyAsync(t => t.Nombre == nombre);

        if (existe)
        {
            return (false,
                "Ya existe un tipo de préstamo con ese nombre.",
                null);
        }

        if (dto.MontoMaximo < dto.MontoMinimo)
        {
            return (false,
                "El monto máximo no puede ser menor al mínimo.",
                null);
        }

        var tipo = new TipoPrestamo
        {
            Nombre = nombre,
            Descripcion = dto.Descripcion.Trim(),
            TasaInteresAnual = dto.TasaInteresAnual,
            MontoMinimo = dto.MontoMinimo,
            MontoMaximo = dto.MontoMaximo,
            PlazoMaximoMeses = dto.PlazoMaximoMeses,
            Estado = true
        };

        _context.TiposPrestamo.Add(tipo);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (false,
                "No se pudo registrar el tipo de préstamo.",
                null);
        }

        return (true,
            "Tipo de préstamo registrado correctamente.",
            ConvertirDTO(tipo));
    }

    // Actualizar tipo de préstamo
    public async Task<(bool Exito, string Mensaje)> ActualizarAsync(
        int id,
        ActualizarTipoPrestamoDTO dto)
    {
        var tipo = await _context.TiposPrestamo.FindAsync(id);

        if (tipo == null)
        {
            return (false, "Tipo de préstamo no encontrado.");
        }

        string nombre = dto.Nombre.Trim();

        bool existe = await _context.TiposPrestamo
            .AnyAsync(t =>
                t.Nombre == nombre &&
                t.Id != id);

        if (existe)
        {
            return (false,
                "Ya existe un tipo de préstamo con ese nombre.");
        }

        if (dto.MontoMaximo < dto.MontoMinimo)
        {
            return (false,
                "El monto máximo no puede ser menor al mínimo.");
        }

        tipo.Nombre = nombre;
        tipo.Descripcion = dto.Descripcion.Trim();
        tipo.TasaInteresAnual = dto.TasaInteresAnual;
        tipo.MontoMinimo = dto.MontoMinimo;
        tipo.MontoMaximo = dto.MontoMaximo;
        tipo.PlazoMaximoMeses = dto.PlazoMaximoMeses;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (false,
                "No se pudo actualizar el tipo de préstamo.");
        }

        return (true,
            "Tipo de préstamo actualizado correctamente.");
    }

    // Activar o desactivar tipo de préstamo
    public async Task<(bool Exito, string Mensaje)> CambiarEstadoAsync(
        int id,
        bool activo)
    {
        var tipo = await _context.TiposPrestamo.FindAsync(id);

        if (tipo == null)
        {
            return (false, "Tipo de préstamo no encontrado.");
        }

        tipo.Estado = activo;

        await _context.SaveChangesAsync();

        return (true, activo
            ? "Tipo de préstamo activado correctamente."
            : "Tipo de préstamo desactivado correctamente.");
    }
}