namespace FinanTech.Api.DTOs;

public class HistorialPagoMensualDTO
{
    public int Anio { get; set; }
    public int Mes { get; set; }

    public string NombreMes { get; set; } = string.Empty;

    public decimal TotalPagado { get; set; }
    public int CantidadPagos { get; set; }
}