using AA1_DWES_HugoMarcuello.Models;

namespace AA1_DWES_HugoMarcuello.Repositories;

public interface IRecetaIngredienteRepository
{
    Task<List<RecetaIngrediente>> GetAllAsync();
    Task<RecetaIngrediente?> GetByIdAsync(int id);
    Task<int> AddAsync(RecetaIngrediente recetaIngrediente);
    Task UpdateAsync(RecetaIngrediente recetaIngrediente);
    Task DeleteAsync(int id);
}
