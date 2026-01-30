using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.Korisnik
{
    public class KorisnikRepository : IKorisnikRepository
    {
        private readonly OnlineMentorshipContext _context;

        public KorisnikRepository(OnlineMentorshipContext context)
        {
            _context = context;
        }

        public async Task<List<Models.Korisnik>> GetAllAsync()
        {
            return await _context.Korisnici
                .Include(k => k.Konzultacije)
                .ToListAsync();
        }

        public async Task<Models.Korisnik?> GetByIdAsync(int id)
        {
            return await _context.Korisnici
                .Include(k => k.Konzultacije)
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task AddAsync(Models.Korisnik korisnik)
        {
            _context.Korisnici.Add(korisnik);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Korisnik korisnik)
        {
            _context.Korisnici.Update(korisnik);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var korisnik = await _context.Korisnici.FindAsync(id);
            if (korisnik != null)
            {
                _context.Korisnici.Remove(korisnik);
                await _context.SaveChangesAsync();
            }
        }
    }
}
