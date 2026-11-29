using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Hubs;
using FinanTech.Api.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class NotificacionService
{
    private readonly ApplicationDbContext _context;

    private readonly IHubContext<NotificacionHub> _hub;

    private readonly ILogger<NotificacionService> _logger;

    public NotificacionService(
        ApplicationDbContext context,
        IHubContext<NotificacionHub> hub,
        ILogger<NotificacionService> logger)
    {
        _context = context;
        _hub = hub;
        _logger = logger;
    }

    // Convertir entidad a DTO
    private static NotificacionDTO ConvertirDTO(
        Notificacion notificacion)
    {
        return new NotificacionDTO
        {
            Id = notificacion.Id,
            Titulo = notificacion.Titulo,
            Mensaje = notificacion.Mensaje,
            Tipo = notificacion.Tipo,
            Leida = notificacion.Leida,
            FechaCreacion = notificacion.FechaCreacion
        };
    }

    // Crear una nueva notificación
    public async Task<NotificacionDTO> CrearAsync(
        int usuarioId,
        string titulo,
        string mensaje,
        string tipo)
    {
        if (string.IsNullOrWhiteSpace(titulo)
            || titulo.Trim().Length > 150)
        {
            throw new ArgumentException(
                "El título de la notificación no es válido.");
        }

        if (string.IsNullOrWhiteSpace(mensaje)
            || mensaje.Trim().Length > 500)
        {
            throw new ArgumentException(
                "El mensaje de la notificación no es válido.");
        }

        if (string.IsNullOrWhiteSpace(tipo)
            || tipo.Trim().Length > 50)
        {
            throw new ArgumentException(
                "El tipo de notificación no es válido.");
        }

        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.Id == usuarioId);

        if (!usuarioExiste)
        {
            throw new InvalidOperationException(
                "El usuario no existe.");
        }

        var notificacion = new Notificacion
        {
            UsuarioId = usuarioId,
            Titulo = titulo.Trim(),
            Mensaje = mensaje.Trim(),
            Tipo = tipo.Trim(),
            Leida = false,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Notificaciones.Add(notificacion);

        await _context.SaveChangesAsync();

        var dto = ConvertirDTO(notificacion);

        await EnviarTiempoRealAsync(
            usuarioId,
            dto);

        return dto;
    }

    // Enviar notificación mediante SignalR
public async Task EnviarTiempoRealAsync(
    int usuarioId,
    NotificacionDTO notificacion)
{
    try
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == usuarioId && u.Estado)
            .Select(u => new
            {
                u.Id,
                u.VersionToken
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
            return;

        await _hub.Clients
            .Group($"usuario-{usuario.Id}-v{usuario.VersionToken}")
            .SendAsync(
                "NuevaNotificacion",
                notificacion);

        await ActualizarContadorAsync(usuarioId);
    }
    catch (Exception ex)
    {
        _logger.LogWarning(
            ex,
            "No se pudo enviar la notificación {Id} "
            + "en tiempo real.",
            notificacion.Id);
    }
}

    // Actualizar contador de notificaciones
    // Actualizar contador de notificaciones
private async Task ActualizarContadorAsync(
    int usuarioId)
{
    try
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == usuarioId && u.Estado)
            .Select(u => new
            {
                u.Id,
                u.VersionToken
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
            return;

        var cantidad = await _context.Notificaciones
            .CountAsync(n =>
                n.UsuarioId == usuarioId
                && !n.Leida);

        await _hub.Clients
            .Group($"usuario-{usuario.Id}-v{usuario.VersionToken}")
            .SendAsync(
                "ActualizarContador",
                cantidad);
    }
    catch (Exception ex)
    {
        _logger.LogWarning(
            ex,
            "No se pudo actualizar el contador "
            + "del usuario {UsuarioId}.",
            usuarioId);
    }
}

    // Listar notificaciones con paginación
    public async Task<NotificacionesListadoDTO>
        ListarAsync(
            int usuarioId,
            int pagina = 1,
            int tamanoPagina = 10,
            bool? leida = null)
    {
        pagina = Math.Clamp(pagina, 1, 1000000);

        tamanoPagina = Math.Clamp(
            tamanoPagina, 1, 100);

        var consulta = _context.Notificaciones
            .AsNoTracking()
            .Where(n => n.UsuarioId == usuarioId);

        var totalNoLeidas = await consulta
            .CountAsync(n => !n.Leida);

        if (leida.HasValue)
        {
            consulta = consulta.Where(
                n => n.Leida == leida.Value);
        }

        var totalRegistros = await consulta
            .CountAsync();

        var notificaciones = await consulta
            .OrderByDescending(n => n.FechaCreacion)
            .ThenByDescending(n => n.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        return new NotificacionesListadoDTO
        {
            PaginaActual = pagina,
            TamanoPagina = tamanoPagina,
            TotalRegistros = totalRegistros,

            TotalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)tamanoPagina),

            TotalNoLeidas = totalNoLeidas,

            Notificaciones = notificaciones
                .Select(ConvertirDTO)
                .ToList()
        };
    }

    // Obtener una notificación específica
    public async Task<NotificacionDTO?> ObtenerPorIdAsync(
        int id,
        int usuarioId)
    {
        var notificacion = await _context.Notificaciones
            .AsNoTracking()
            .FirstOrDefaultAsync(n =>
                n.Id == id
                && n.UsuarioId == usuarioId);

        return notificacion == null
            ? null
            : ConvertirDTO(notificacion);
    }

    // Obtener resumen de notificaciones
    public async Task<NotificacionesResumenDTO>
        ObtenerResumenAsync(int usuarioId)
    {
        var resumen = await _context.Notificaciones
            .AsNoTracking()
            .Where(n => n.UsuarioId == usuarioId)
            .GroupBy(n => n.UsuarioId)
            .Select(g => new NotificacionesResumenDTO
            {
                TotalNotificaciones = g.Count(),

                NotificacionesLeidas =
                    g.Count(n => n.Leida),

                NotificacionesNoLeidas =
                    g.Count(n => !n.Leida),

                UltimaNotificacion =
                    g.Max(n => n.FechaCreacion)
            })
            .FirstOrDefaultAsync();

        return resumen
            ?? new NotificacionesResumenDTO();
    }

    // Contar notificaciones no leídas
    public async Task<int> ContarNoLeidasAsync(
        int usuarioId)
    {
        return await _context.Notificaciones
            .CountAsync(n =>
                n.UsuarioId == usuarioId
                && !n.Leida);
    }

    // Marcar una notificación como leída
    public async Task<bool> MarcarLeidaAsync(
        int id,
        int usuarioId)
    {
        var notificacion = await _context.Notificaciones
            .FirstOrDefaultAsync(n =>
                n.Id == id
                && n.UsuarioId == usuarioId);

        if (notificacion == null)
            return false;

        if (notificacion.Leida)
            return true;

        notificacion.Leida = true;

        await _context.SaveChangesAsync();

        await ActualizarContadorAsync(usuarioId);

        return true;
    }

    // Marcar todas las notificaciones como leídas
    public async Task<int> MarcarTodasLeidasAsync(
        int usuarioId)
    {
        var cantidad = await _context.Notificaciones
            .Where(n =>
                n.UsuarioId == usuarioId
                && !n.Leida)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    n => n.Leida,
                    true));

        await ActualizarContadorAsync(usuarioId);

        return cantidad;
    }

    // Eliminar una notificación
    public async Task<bool> EliminarAsync(
        int id,
        int usuarioId)
    {
        var cantidad = await _context.Notificaciones
            .Where(n =>
                n.Id == id
                && n.UsuarioId == usuarioId)
            .ExecuteDeleteAsync();

        if (cantidad == 0)
            return false;

        await ActualizarContadorAsync(usuarioId);

        return true;
    }
}