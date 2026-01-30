using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.Mentor
{
    public interface IMentorRepository
    {
        Task<List<Models.Mentor>> GetAllAsync();
        Task<Models.Mentor?> GetByIdAsync(int id);
        Task AddAsync(Models.Mentor mentor);
        Task UpdateAsync(Models.Mentor mentor);
        Task DeleteAsync(int id);
    }
}
