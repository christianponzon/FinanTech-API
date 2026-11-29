namespace FinanTech.Api.DTOs;

public class PrestamoDTO
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public int TipoPrestamoId { get; set; }

    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoSolicitado { get; set; }

    public decimal TasaInteresAnual { get; set; }

    public int PlazoMeses { get; set; }

    public decimal MontoTotal { get; set; }

    public decimal SaldoPendiente { get; set; }

    public string Estado { get; set; } = string.Empty;

    public DateTime FechaSolicitud { get; set; }

    public DateTime? FechaAprobacion { get; set; }
}