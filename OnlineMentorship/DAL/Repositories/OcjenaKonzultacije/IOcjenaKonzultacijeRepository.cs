using System.Collections.Generic;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Models
{
    public interface IOcjenaKonzultacijeRepository
    {
        Task<List<OcjenaKonzultacije>> GetAllAsync();
        Task<OcjenaKonzultacije?> GetByIdAsync(int id);
        Task AddAsync(OcjenaKonzultacije ocjena);
        Task UpdateAsync(OcjenaKonzultacije ocjena);
        Task DeleteAsync(int id);
    }
}
