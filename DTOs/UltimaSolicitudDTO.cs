namespace FinanTech.Api.DTOs;

public class UltimaSolicitudDTO
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }

    public string Cliente { get; set; } = string.Empty;
    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoSolicitado { get; set; }
    public int PlazoMeses { get; set; }
    public decimal TasaInteresAnual { get; set; }

    public string Estado { get; set; } = string.Empty;

    public DateTime FechaSolicitud { get; set; }
}