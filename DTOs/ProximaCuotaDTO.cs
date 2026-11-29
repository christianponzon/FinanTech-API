namespace FinanTech.Api.DTOs;

public class ProximaCuotaDTO
{
    public int Id { get; set; }
    public int PrestamoId { get; set; }

    public string TipoPrestamo { get; set; } = string.Empty;

    public int NumeroCuota { get; set; }

    public decimal Monto { get; set; }
    public decimal MontoPagado { get; set; }
    public decimal SaldoPendiente { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public int DiasRestantes { get; set; }

    public string Estado { get; set; } = string.Empty;
}