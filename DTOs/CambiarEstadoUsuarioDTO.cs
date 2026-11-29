using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs
{
    public class CambiarEstadoUsuarioDTO
    {
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public bool? Activo { get; set; }
    }
}