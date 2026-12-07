namespace AA1_DWES_HugoMarcuello.Dtos;
using System.ComponentModel.DataAnnotations;
using AA1_DWES_HugoMarcuello.Models;

public class RecetaInDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tiempo de preparación es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "El tiempo de preparación debe ser mayor que 0")]
    public int TiempoPreparacion { get; set; }

    [Required(ErrorMessage = "La dificultad es obligatoria")]
    [Range(0, 2, ErrorMessage = "La dificultad debe estar entre 0 y 2")]
    public required Dificultad Dificultad { get; set; }

    [Required(ErrorMessage = "El número de personas es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "El número de personas debe ser mayor que 0")]
    public int NumeroPersonas { get; set; }

    public bool Publicada { get; set; }

    public string? ImagenUrl { get; set; }= string.Empty;
}