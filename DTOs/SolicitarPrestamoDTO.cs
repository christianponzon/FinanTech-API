using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class SolicitarPrestamoDTO
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Debe seleccionar un tipo de préstamo válido.")]
    public int TipoPrestamoId { get; set; }

    [Range(typeof(decimal), "1", "10000000",
        ErrorMessage = "El monto solicitado no es válido.")]
    public decimal MontoSolicitado { get; set; }

    [Range(1, 360,
        ErrorMessage = "El plazo debe estar entre 1 y 360 meses.")]
    public int PlazoMeses { get; set; }

    [Required(ErrorMessage = "El motivo del préstamo es obligatorio.")]
    [StringLength(500, MinimumLength = 10,
        ErrorMessage = "El motivo debe contener entre 10 y 500 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}