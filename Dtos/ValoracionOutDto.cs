namespace AA1_DWES_HugoMarcuello.Dtos;

public class ValoracionOutDto
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public int Puntuacion { get; set; }
    public string? Comentario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
