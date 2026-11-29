using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class RechazarPrestamoDTO
{
    [Required(ErrorMessage = "El motivo del rechazo es obligatorio.")]
    [StringLength(500, MinimumLength = 10,
        ErrorMessage = "El motivo debe contener entre 10 y 500 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}