using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class LoginDTO
{
    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}