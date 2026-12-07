using AA1_DWES_HugoMarcuello.Models;

namespace AA1_DWES_HugoMarcuello.Repositories;

public interface IValoracionRepository
{
    Task<List<Valoracion>> GetAllAsync();
    Task<Valoracion?> GetByIdAsync(int id);
    Task<int> AddAsync(Valoracion valoracion);
    Task UpdateAsync(Valoracion valoracion);
    Task DeleteAsync(int id);
}
