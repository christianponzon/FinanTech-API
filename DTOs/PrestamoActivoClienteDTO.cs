namespace FinanTech.Api.DTOs;

public class PrestamoActivoClienteDTO
{
    public int Id { get; set; }

    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoSolicitado { get; set; }
    public decimal TasaInteresAnual { get; set; }
    public int PlazoMeses { get; set; }

    public decimal MontoTotal { get; set; }
    public decimal TotalPagado { get; set; }
    public decimal SaldoPendiente { get; set; }

    public int TotalCuotas { get; set; }
    public int CuotasPagadas { get; set; }
    public int CuotasPendientes { get; set; }
    public int CuotasParciales { get; set; }
    public int CuotasVencidas { get; set; }

    public decimal PorcentajePagado { get; set; }

    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public DateTime? ProximoVencimiento { get; set; }

    public decimal MontoProximaCuota { get; set; }

    public string Estado { get; set; } = string.Empty;
}