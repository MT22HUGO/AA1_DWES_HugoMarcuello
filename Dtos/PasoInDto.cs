using System.ComponentModel.DataAnnotations;

namespace AA1_DWES_HugoMarcuello.Dtos;

public class PasoInDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID de la receta debe ser mayor que 0")]
    public int RecetaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El número de paso debe ser mayor que 0")]
    public int NumeroPaso { get; set; }

    [Required(ErrorMessage = "Las instrucciones son obligatorias")]
    public string Instrucciones { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "El tiempo estimado debe ser mayor que 0")]
    public int TiempoEstimado { get; set; }
}
