using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class VerificarCodigoDTO
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9]{6}$",
        ErrorMessage = "El código debe tener 6 dígitos.")]
    public string Codigo { get; set; } = string.Empty;
}