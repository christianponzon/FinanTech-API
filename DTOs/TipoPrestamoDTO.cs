namespace FinanTech.Api.DTOs;

public class TipoPrestamoDTO
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public decimal TasaInteresAnual { get; set; }

    public decimal MontoMinimo { get; set; }

    public decimal MontoMaximo { get; set; }

    public int PlazoMaximoMeses { get; set; }

    public bool Activo { get; set; }
}