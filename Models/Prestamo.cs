namespace FinanTech.Api.Models;

public class Prestamo
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public int TipoPrestamoId { get; set; }

    public TipoPrestamo TipoPrestamo { get; set; } = null!;

    public decimal MontoSolicitado { get; set; }

    public decimal TasaInteresAnual { get; set; }

    public int PlazoMeses { get; set; }

    public decimal MontoTotal { get; set; }

    public decimal SaldoPendiente { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public string Estado { get; set; } = "Pendiente";

    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

    public DateTime? FechaAprobacion { get; set; }

    public string? Observaciones { get; set; }

    public ICollection<Cuota> Cuotas { get; set; }
        = new List<Cuota>();
}