namespace FinanTech.Api.DTOs;

public class DashboardClienteResumenDTO
{
    public int UsuarioId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;

    public int TotalPrestamos { get; set; }
    public int PrestamosActivos { get; set; }
    public int PrestamosPendientes { get; set; }
    public int PrestamosRechazados { get; set; }
    public int PrestamosFinalizados { get; set; }

    public decimal TotalMontoSolicitado { get; set; }
    public decimal TotalMontoAprobado { get; set; }
    public decimal TotalPagado { get; set; }
    public decimal SaldoPendiente { get; set; }

    public int TotalCuotas { get; set; }
    public int CuotasPagadas { get; set; }
    public int CuotasPendientes { get; set; }
    public int CuotasParciales { get; set; }
    public int CuotasVencidas { get; set; }

    public int TotalPagos { get; set; }
    public decimal PorcentajePagado { get; set; }

    public DateTime? ProximoVencimiento { get; set; }
    public decimal MontoProximaCuota { get; set; }
}