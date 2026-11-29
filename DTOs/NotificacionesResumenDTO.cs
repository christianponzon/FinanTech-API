namespace FinanTech.Api.DTOs;

public class NotificacionesResumenDTO
{
    public int TotalNotificaciones { get; set; }

    public int NotificacionesLeidas { get; set; }

    public int NotificacionesNoLeidas { get; set; }

    public DateTime? UltimaNotificacion { get; set; }
}