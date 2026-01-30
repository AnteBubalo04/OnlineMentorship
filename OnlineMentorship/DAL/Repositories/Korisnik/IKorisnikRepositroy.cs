using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.Korisnik
{
    public interface IKorisnikRepository
    {
        Task<List<Models.Korisnik>> GetAllAsync();
        Task<Models.Korisnik?> GetByIdAsync(int id);
        Task AddAsync(Models.Korisnik korisnik);
        Task UpdateAsync(Models.Korisnik korisnik);
        Task DeleteAsync(int id);
    }
}
