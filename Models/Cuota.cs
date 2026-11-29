namespace FinanTech.Api.Models;

public class Cuota
{
    public int Id { get; set; }

    public int PrestamoId { get; set; }

    public Prestamo Prestamo { get; set; } = null!;

    public int NumeroCuota { get; set; }

    public decimal Monto { get; set; }

    public decimal MontoPagado { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public DateTime? FechaPago { get; set; }

    public string Estado { get; set; } = "Pendiente";

    public ICollection<Pago> Pagos { get; set; }
        = new List<Pago>();
}