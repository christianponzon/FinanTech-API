namespace FinanTech.Api.Models;

public class RecordatorioCuota
{
    public int Id { get; set; }

    public int CuotaId { get; set; }

    public Cuota Cuota { get; set; } = null!;

    public string Tipo { get; set; } = string.Empty;

    public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
}