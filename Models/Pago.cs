namespace FinanTech.Api.Models;

public class Pago
{
    public int Id { get; set; }

    public int CuotaId { get; set; }

    public Cuota Cuota { get; set; } = null!;

    public decimal Monto { get; set; }

    public string MetodoPago { get; set; } = string.Empty;

    public string CodigoOperacion { get; set; } = string.Empty;

    public string Estado { get; set; } = "Pendiente";

    public DateTime FechaPago { get; set; } = DateTime.UtcNow;
}