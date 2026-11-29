namespace FinanTech.Api.DTOs;

public class UltimoPagoDTO
{
    public int Id { get; set; }
    public int PrestamoId { get; set; }
    public int CuotaId { get; set; }
    public int NumeroCuota { get; set; }

    public string Cliente { get; set; } = string.Empty;
    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal Monto { get; set; }

    public string MetodoPago { get; set; } = string.Empty;
    public string CodigoOperacion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;

    public DateTime FechaPago { get; set; }
}