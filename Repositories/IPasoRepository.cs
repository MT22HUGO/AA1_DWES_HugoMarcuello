using AA1_DWES_HugoMarcuello.Models;

namespace AA1_DWES_HugoMarcuello.Repositories;

public interface IPasoRepository
{
    Task<List<Paso>> GetAllAsync();
    Task<Paso?> GetByIdAsync(int id);
    Task<int> AddAsync(Paso paso);
    Task UpdateAsync(Paso paso);
    Task DeleteAsync(int id);
}
