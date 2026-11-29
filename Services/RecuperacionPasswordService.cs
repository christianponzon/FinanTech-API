using System.Security.Cryptography;
using System.Text;
using System.Data;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class RecuperacionPasswordService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<RecuperacionPasswordService> _logger;

    public RecuperacionPasswordService(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        ILogger<RecuperacionPasswordService> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    // Generar código de recuperación
    public async Task RecuperarAsync(
        RecuperarPasswordDTO dto)
    {
        // Por ahora solo disponible en desarrollo
        if (!_environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "El servicio de correo no está configurado.");
        }

        var correo = dto.Correo.Trim().ToLowerInvariant();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Correo == correo && u.Estado);

        if (usuario == null)
        {
            return;
        }

        var ahora = DateTime.UtcNow;

        // Limitar solicitudes consecutivas
        var solicitudReciente = await _context
            .RecuperacionesPassword.AnyAsync(r =>
                r.UsuarioId == usuario.Id &&
                r.FechaCreacion > ahora.AddMinutes(-1));

        if (solicitudReciente)
        {
            return;
        }

        // Invalidar códigos anteriores
        var anteriores = await _context
            .RecuperacionesPassword
            .Where(r => r.UsuarioId == usuario.Id &&
                        !r.Utilizado)
            .ToListAsync();

        foreach (var anterior in anteriores)
        {
            anterior.Utilizado = true;
        }

        // Generar código seguro de seis dígitos
        var codigo = RandomNumberGenerator
            .GetInt32(0, 1000000)
            .ToString("D6");

        var recuperacion = new RecuperacionPassword
        {
            UsuarioId = usuario.Id,

            CodigoHash = BCrypt.Net.BCrypt
                .HashPassword(codigo),

            FechaCreacion = ahora,

            FechaExpiracion = ahora.AddMinutes(10),

            Intentos = 0,

            Utilizado = false
        };

        _context.RecuperacionesPassword
            .Add(recuperacion);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        // Simulación de correo: solo en desarrollo
        _logger.LogInformation(
            "Código de recuperación de prueba: {Codigo}",
            codigo);
    }

    // Verificar código
    public async Task<bool> VerificarAsync(
        VerificarCodigoDTO dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var recuperacion = await ObtenerRecuperacionAsync(
            dto.Correo);

        if (recuperacion == null)
        {
            return false;
        }

        bool valido = BCrypt.Net.BCrypt.Verify(
            dto.Codigo,
            recuperacion.CodigoHash);

        if (!valido)
        {
            recuperacion.Intentos++;

            if (recuperacion.Intentos >= 5)
            {
                recuperacion.Utilizado = true;
            }

            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        return valido;
    }

    // Restablecer contraseña
    public async Task<bool> RestablecerAsync(
        RestablecerPasswordDTO dto)
    {
        if (dto.NuevaPassword != dto.ConfirmarPassword)
        {
            return false;
        }

        if (Encoding.UTF8.GetByteCount(
            dto.NuevaPassword) > 72)
        {
            return false;
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var recuperacion = await ObtenerRecuperacionAsync(
            dto.Correo);

        if (recuperacion == null)
        {
            return false;
        }

        bool codigoValido = BCrypt.Net.BCrypt.Verify(
            dto.Codigo,
            recuperacion.CodigoHash);

        if (!codigoValido)
        {
            recuperacion.Intentos++;

            if (recuperacion.Intentos >= 5)
            {
                recuperacion.Utilizado = true;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return false;
        }

        // Actualizar contraseña
recuperacion.Usuario.PasswordHash =
    BCrypt.Net.BCrypt.HashPassword(
        dto.NuevaPassword);

// Invalidar los tokens anteriores
recuperacion.Usuario.VersionToken++;

        // Impedir que el código vuelva a utilizarse
        recuperacion.Utilizado = true;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    // Obtener código vigente
    private async Task<RecuperacionPassword?>
        ObtenerRecuperacionAsync(string correo)
    {
        correo = correo.Trim().ToLowerInvariant();

        var ahora = DateTime.UtcNow;

        return await _context.RecuperacionesPassword
            .Include(r => r.Usuario)
            .Where(r =>
                r.Usuario.Correo == correo &&
                r.Usuario.Estado &&
                !r.Utilizado &&
                r.Intentos < 5 &&
                r.FechaExpiracion > ahora)
            .OrderByDescending(r => r.FechaCreacion)
            .FirstOrDefaultAsync();
    }
}