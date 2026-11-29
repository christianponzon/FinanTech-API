using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class RecuperarPasswordDTO
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;
}