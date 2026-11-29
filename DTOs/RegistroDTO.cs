using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class RegistroDTO
{
    [Required]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9]{8}$",
        ErrorMessage = "El DNI debe tener 8 dígitos.")]
    public string Dni { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [StringLength(72)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9]{9}$",
        ErrorMessage = "El teléfono debe tener 9 dígitos.")]
    public string Telefono { get; set; } = string.Empty;
}