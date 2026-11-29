using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class CrearTipoPrestamoDTO : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "100",
        ErrorMessage = "La tasa de interés debe estar entre 0.01 y 100.")]
    public decimal TasaInteresAnual { get; set; }

    [Range(typeof(decimal), "1", "10000000",
        ErrorMessage = "El monto mínimo no es válido.")]
    public decimal MontoMinimo { get; set; }

    [Range(typeof(decimal), "1", "10000000",
        ErrorMessage = "El monto máximo no es válido.")]
    public decimal MontoMaximo { get; set; }

    [Range(1, 360,
        ErrorMessage = "El plazo debe estar entre 1 y 360 meses.")]
    public int PlazoMaximoMeses { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (MontoMaximo < MontoMinimo)
        {
            yield return new ValidationResult(
                "El monto máximo no puede ser menor que el monto mínimo.",
                new[] { nameof(MontoMaximo) });
        }
    }
}