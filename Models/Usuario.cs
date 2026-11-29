namespace FinanTech.Api.Models;

public class Usuario
{
    public int Id { get; set; }

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Dni { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public bool Estado { get; set; } = true;

    // Control de seguridad de los tokens JWT
    public int VersionToken { get; set; } = 1;

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public int RolId { get; set; }

    public Rol Rol { get; set; } = null!;

    public ICollection<Prestamo> Prestamos { get; set; }
        = new List<Prestamo>();

    public ICollection<Notificacion> Notificaciones { get; set; }
        = new List<Notificacion>();
}