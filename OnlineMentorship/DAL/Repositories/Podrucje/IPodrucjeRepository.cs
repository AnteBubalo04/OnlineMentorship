using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.Podrucje
{
    public interface IPodrucjeRepository
    {
        Task<List<Models.Podrucje>> GetAllAsync();
        Task<Models.Podrucje?> GetByIdAsync(int id);
        Task AddAsync(Models.Podrucje podrucje);
        Task UpdateAsync(Models.Podrucje podrucje);
        Task DeleteAsync(int id);
        Task<List<Models.Podrucje>> GetByVrstaDjelatnostiIdAsync(int djelatnostId);

    }
}
