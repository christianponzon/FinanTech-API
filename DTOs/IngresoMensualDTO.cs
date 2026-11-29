namespace FinanTech.Api.DTOs;

public class IngresoMensualDTO
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public string NombreMes { get; set; } = string.Empty;
    public decimal TotalIngresos { get; set; }
    public int CantidadPagos { get; set; }
}