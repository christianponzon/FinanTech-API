namespace FinanTech.Api.DTOs;

public class ComprobantePagoDTO
{
    public string NumeroComprobante { get; set; } = string.Empty;

    public string Empresa { get; set; } = "FinanTech Solutions";

    public int PagoId { get; set; }

    public int PrestamoId { get; set; }

    public int CuotaId { get; set; }

    public int NumeroCuota { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public string Dni { get; set; } = string.Empty;

    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoPagado { get; set; }

    public string Moneda { get; set; } = "PEN";

    public string MetodoPago { get; set; } = string.Empty;

    public string CodigoOperacion { get; set; } = string.Empty;

    public DateTime FechaPago { get; set; }

    public string EstadoPago { get; set; } = string.Empty;
}