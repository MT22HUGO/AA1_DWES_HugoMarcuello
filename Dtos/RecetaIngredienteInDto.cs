using System.ComponentModel.DataAnnotations;

namespace AA1_DWES_HugoMarcuello.Dtos;

public class RecetaIngredienteInDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID de la receta debe ser mayor que 0")]
    public int RecetaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del ingrediente debe ser mayor que 0")]
    public int IngredienteId { get; set; }

    [Range( 0.01, 999.99,
        ErrorMessage = "La cantidad debe estar entre 0,01 y 999,99")]
    public decimal Cantidad { get; set; }

    [Required(ErrorMessage = "La unidad es obligatoria")]
    [StringLength(50, ErrorMessage = "La unidad no puede superar los 50 caracteres")]
    public string Unidad { get; set; } = string.Empty;
}
