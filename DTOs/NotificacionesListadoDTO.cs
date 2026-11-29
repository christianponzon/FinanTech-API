namespace FinanTech.Api.DTOs;

public class NotificacionesListadoDTO
{
    public int PaginaActual { get; set; }

    public int TamanoPagina { get; set; }

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public int TotalNoLeidas { get; set; }

    public List<NotificacionDTO> Notificaciones { get; set; }
        = new List<NotificacionDTO>();
}