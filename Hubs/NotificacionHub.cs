using System.Security.Claims;
using FinanTech.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Hubs;

[Authorize(Roles = "Administrador,Cliente")]
public class NotificacionHub : Hub
{
    private readonly ApplicationDbContext _context;

    public NotificacionHub(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public override async Task OnConnectedAsync()
    {
        var usuarioId = Context.User?
            .FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Context.User?
            .FindFirst("sub")?.Value;

        var versionToken = Context.User?
            .FindFirst("token_version")?.Value;

        var rol = Context.User?
            .FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(usuarioId, out var id)
            || id <= 0
            || !int.TryParse(versionToken, out var version))
        {
            Context.Abort();
            return;
        }

        var usuarioValido = await _context.Usuarios
            .AsNoTracking()
            .AnyAsync(
                u => u.Id == id
                    && u.Estado
                    && u.VersionToken == version
                    && u.Rol.Nombre == rol,
                Context.ConnectionAborted);

        if (!usuarioValido)
        {
            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"usuario-{id}-v{version}",
            Context.ConnectionAborted);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(
        Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}