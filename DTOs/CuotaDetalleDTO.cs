namespace FinanTech.Api.DTOs;

public class CuotaDetalleDTO : CuotaDTO
{
    public int UsuarioId { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoPrestamo { get; set; }

    public int PlazoMeses { get; set; }

    public string EstadoPrestamo { get; set; } = string.Empty;
}