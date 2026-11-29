using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class AprobarPrestamoDTO
{
    [StringLength(500,
        ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
    public string? Observaciones { get; set; }
}