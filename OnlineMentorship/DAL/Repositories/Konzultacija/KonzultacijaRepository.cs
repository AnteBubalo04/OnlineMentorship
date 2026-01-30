using DAL.Enums;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Konzultacija
{
    public class KonzultacijaRepository : IKonzultacijaRepository
    {
        private readonly OnlineMentorshipContext _context;

        public KonzultacijaRepository(OnlineMentorshipContext context)
        {
            _context = context;
        }

        private async Task AutoMarkOdrzanoAsync(List<Models.Konzultacija> konzultacije)
        {
            var changed = false;

            foreach (var k in konzultacije)
            {
                if (k.Status == Status.Prihvaceno)
                {
                    var trajanje = k.TrajanjeMin <= 0 ? 90 : k.TrajanjeMin;
                    if (k.DatumVrijeme.AddMinutes(trajanje) < DateTime.Now)
                    {
                        k.Status = Status.Odrzano;
                        changed = true;
                    }
                }
            }

            if (changed)
                await _context.SaveChangesAsync();
        }

        public async Task<List<Models.Konzultacija>> GetAllAsync()
        {
            var list = await _context.Konzultacije
                .Include(k => k.Mentor)
                .Include(k => k.Korisnik)
                .Include(k => k.Ocjena)
                .OrderByDescending(k => k.DatumVrijeme)
                .ToListAsync();

            await AutoMarkOdrzanoAsync(list);
            return list;
        }

        public async Task<Models.Konzultacija?> GetByIdAsync(int id)
        {
            var k = await _context.Konzultacije
                .Include(x => x.Mentor)
                .Include(x => x.Korisnik)
                .Include(x => x.Ocjena)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (k != null)
                await AutoMarkOdrzanoAsync(new List<Models.Konzultacija> { k });

            return k;
        }

        public async Task<List<Models.Konzultacija>> GetForMentorAsync(int mentorId)
        {
            var list = await _context.Konzultacije
                .Include(k => k.Mentor)
                .Include(k => k.Korisnik)
                .Include(k => k.Ocjena)
                .Where(k => k.MentorId == mentorId)
                .OrderByDescending(k => k.DatumVrijeme)
                .ToListAsync();

            await AutoMarkOdrzanoAsync(list);
            return list;
        }

        public async Task<List<Models.Konzultacija>> GetForKorisnikAsync(int korisnikId)
        {
            var list = await _context.Konzultacije
                .Include(k => k.Mentor)
                .Include(k => k.Korisnik)
                .Include(k => k.Ocjena)
                .Where(k => k.KorisnikId == korisnikId)
                .OrderByDescending(k => k.DatumVrijeme)
                .ToListAsync();

            await AutoMarkOdrzanoAsync(list);
            return list;
        }

        public async Task AddAsync(Models.Konzultacija konzultacija)
        {
            _context.Konzultacije.Add(konzultacija);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Konzultacija konzultacija)
        {
            _context.Konzultacije.Update(konzultacija);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int id, Status status)
        {
            var k = await _context.Konzultacije.FindAsync(id);
            if (k == null) return;

            k.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var k = await _context.Konzultacije.FindAsync(id);
            if (k == null) return;

            _context.Konzultacije.Remove(k);
            await _context.SaveChangesAsync();
        }

        // NOVO: zabrana duple rezervacije istog mentora u isto vrijeme
        public async Task<bool> IsMentorSlotTakenAsync(int mentorId, DateTime datumVrijeme)
        {
            return await _context.Konzultacije.AnyAsync(k =>
                k.MentorId == mentorId
                && k.DatumVrijeme == datumVrijeme
                // minimalno: odbijene ne računamo kao zauzete (ako želiš drugačije, reci)
                && k.Status != Status.Odbijeno
            );
        }
    }
}
