using DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Models
{
    public interface IMentorPodrucjeRepository
    {
        Task<IEnumerable<MentorPodrucje>> GetAllAsync();
        Task<MentorPodrucje> GetByIdAsync(int mentorId, int podrucjeId); 
        Task<IEnumerable<Podrucje>> GetPodrucjaByMentorIdAsync(int mentorId);
        Task<IEnumerable<Mentor>> GetMentoriByPodrucjeIdAsync(int podrucjeId);
        Task AddAsync(MentorPodrucje mentorPodrucje);
        Task UpdateAsync(MentorPodrucje mentorPodrucje); 
        Task DeleteAsync(int mentorId, int podrucjeId);
    }
}
