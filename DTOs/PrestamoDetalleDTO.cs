namespace FinanTech.Api.DTOs;

public class PrestamoDetalleDTO : PrestamoDTO
{
    public string Dni { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Motivo { get; set; } = string.Empty;

    public string? Observaciones { get; set; }
}