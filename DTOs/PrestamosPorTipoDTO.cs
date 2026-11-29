namespace FinanTech.Api.DTOs;

public class PrestamosPorTipoDTO
{
    public int TipoPrestamoId { get; set; }

    public string NombreTipoPrestamo { get; set; } = string.Empty;

    public int CantidadPrestamos { get; set; }
    public int CantidadAprobados { get; set; }
    public int CantidadPendientes { get; set; }
    public int CantidadRechazados { get; set; }

    public decimal MontoTotalSolicitado { get; set; }
    public decimal MontoTotalAprobado { get; set; }
    public decimal Porcentaje { get; set; }
}