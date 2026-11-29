namespace FinanTech.Api.DTOs;

public class DashboardResumenDTO
{
    public int TotalClientes { get; set; }
    public int ClientesActivos { get; set; }
    public int ClientesInactivos { get; set; }

    public int TotalPrestamos { get; set; }
    public int PrestamosPendientes { get; set; }
    public int PrestamosAprobados { get; set; }
    public int PrestamosRechazados { get; set; }
    public int PrestamosEnPago { get; set; }
    public int PrestamosFinalizados { get; set; }

    public decimal TotalMontoSolicitado { get; set; }
    public decimal TotalMontoAprobado { get; set; }
    public decimal TotalRecaudado { get; set; }
    public decimal TotalSaldoPendiente { get; set; }
    public decimal IngresosMesActual { get; set; }

    public int TotalCuotas { get; set; }
    public int CuotasPagadas { get; set; }
    public int CuotasPendientes { get; set; }
    public int CuotasParciales { get; set; }
    public int CuotasVencidas { get; set; }

    public int TotalPagos { get; set; }
    public int TiposPrestamoActivos { get; set; }
}