using AA1_DWES_HugoMarcuello.Models;

namespace AA1_DWES_HugoMarcuello.Repositories;

public interface IIngredienteRepository
{
    Task<List<Ingrediente>> GetAllAsync();
    Task<Ingrediente?> GetByIdAsync(int id);
    Task<int> AddAsync(Ingrediente ingrediente);
    Task UpdateAsync(Ingrediente ingrediente);
    Task DeleteAsync(int id);
}
