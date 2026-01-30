using DAL.Enums;
using DAL.Models;

namespace DAL.Repositories.Konzultacija
{
    public interface IKonzultacijaRepository
    {
        Task<List<Models.Konzultacija>> GetAllAsync();
        Task<Models.Konzultacija?> GetByIdAsync(int id);
        Task AddAsync(Models.Konzultacija konzultacija);
        Task UpdateAsync(Models.Konzultacija konzultacija);
        Task DeleteAsync(int id);

        Task<List<DAL.Models.Konzultacija>> GetForMentorAsync(int mentorId);
        Task<List<DAL.Models.Konzultacija>> GetForKorisnikAsync(int korisnikId);

        Task UpdateStatusAsync(int id, Status status);

        Task<bool> IsMentorSlotTakenAsync(int mentorId, DateTime datumVrijeme);
    }
}
