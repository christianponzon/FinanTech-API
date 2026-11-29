namespace FinanTech.Api.Models;

public class RecuperacionPassword
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public string CodigoHash { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }
        = DateTime.UtcNow;

    public DateTime FechaExpiracion { get; set; }

    public int Intentos { get; set; } = 0;

    public bool Utilizado { get; set; } = false;
}