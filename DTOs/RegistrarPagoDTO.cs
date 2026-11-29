using System.ComponentModel.DataAnnotations;

namespace FinanTech.Api.DTOs;

public class RegistrarPagoDTO
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Debe seleccionar una cuota válida.")]
    public int CuotaId { get; set; }

    [Range(typeof(decimal), "0.01", "10000000",
        ErrorMessage = "El monto del pago debe ser mayor a cero.")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "El método de pago es obligatorio.")]
    [StringLength(50)]
    public string MetodoPago { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código de operación es obligatorio.")]
    [StringLength(100, MinimumLength = 3)]
    public string CodigoOperacion { get; set; } = string.Empty;
}