namespace FinanTech.Api.DTOs;

public class CuotaDTO
{
    public int Id { get; set; }

    public int PrestamoId { get; set; }

    public int NumeroCuota { get; set; }

    public decimal Monto { get; set; }

    public decimal MontoPagado { get; set; }

    public decimal SaldoPendiente { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public DateTime? FechaPago { get; set; }

    public string Estado { get; set; } = string.Empty;

    public int DiasVencidos { get; set; }
}