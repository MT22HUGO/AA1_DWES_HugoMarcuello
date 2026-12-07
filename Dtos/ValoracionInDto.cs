using System.ComponentModel.DataAnnotations;

namespace AA1_DWES_HugoMarcuello.Dtos;

public class ValoracionInDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID de la receta debe ser mayor que 0")]
    public int RecetaId { get; set; }

    [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5")]
    public int Puntuacion { get; set; }

    [StringLength(500, ErrorMessage = "El comentario no puede superar los 500 caracteres")]
    public string? Comentario { get; set; }
}
