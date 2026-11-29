namespace FinanTech.Api.DTOs;

public class PrestamosPorEstadoDTO
{
    public string Estado { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Porcentaje { get; set; }
}