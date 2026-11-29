namespace FinanTech.Api.DTOs;

public class PagoDetalleDTO : PagoDTO
{
    public int UsuarioId { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public string Dni { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoCuota { get; set; }

    public decimal MontoPagadoCuota { get; set; }

    public decimal SaldoPendienteCuota { get; set; }

    public decimal SaldoPendientePrestamo { get; set; }

    public string EstadoCuota { get; set; } = string.Empty;

    public string EstadoPrestamo { get; set; } = string.Empty;
}