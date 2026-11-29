using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class RestablecerPasswordDTO
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9]{6}$",
        ErrorMessage = "El código debe tener 6 dígitos.")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [StringLength(72)]
    public string NuevaPassword { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(NuevaPassword),
        ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}