namespace FinanTech.Api.DTOs;

public class CronogramaDTO
{
    public int PrestamoId { get; set; }

    public int UsuarioId { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public string TipoPrestamo { get; set; } = string.Empty;

    public decimal MontoSolicitado { get; set; }

    public decimal TasaInteresAnual { get; set; }

    public decimal MontoTotal { get; set; }

    public decimal TotalPagado { get; set; }

    public decimal SaldoPendiente { get; set; }

    public int TotalCuotas { get; set; }

    public int CuotasPagadas { get; set; }

    public int CuotasPendientes { get; set; }

    public int CuotasParciales { get; set; }

    public int CuotasVencidas { get; set; }

    public decimal PorcentajePagado { get; set; }

    public string EstadoPrestamo { get; set; } = string.Empty;

    public DateTime? ProximoVencimiento { get; set; }

    public List<CuotaDTO> Cuotas { get; set; }
        = new List<CuotaDTO>();
}