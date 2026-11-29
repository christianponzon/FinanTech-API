using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class CambiarEstadoTipoPrestamoDTO
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public bool? Activo { get; set; }
}