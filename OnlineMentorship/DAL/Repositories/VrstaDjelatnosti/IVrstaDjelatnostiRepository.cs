using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.VrstaDjelatnosti
{
    public interface IVrstaDjelatnostiRepository
    {
        Task<List<Models.VrstaDjelatnosti>> GetAllAsync();
        Task<Models.VrstaDjelatnosti?> GetByIdAsync(int id);
        Task AddAsync(Models.VrstaDjelatnosti djelatnost);
        Task UpdateAsync(Models.VrstaDjelatnosti djelatnost);
        Task DeleteAsync(int id);
    }
}
