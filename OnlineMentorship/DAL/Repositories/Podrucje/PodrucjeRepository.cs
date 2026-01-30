using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.Podrucje
{
    public class PodrucjeRepository : IPodrucjeRepository
    {
        private readonly OnlineMentorshipContext _context;

        public PodrucjeRepository(OnlineMentorshipContext context)
        {
            _context = context;
        }

        public async Task<List<Models.Podrucje>> GetAllAsync()
        {
            return await _context.Podrucja
                .Include(p => p.MentorPodrucja)
                    .ThenInclude(mp => mp.Mentor)
                    .Include(p => p.VrstaDjelatnosti)
                .ToListAsync();
        }

        public async Task<Models.Podrucje?> GetByIdAsync(int id)
        {
            return await _context.Podrucja
                .Include(p => p.VrstaDjelatnosti)
                .Include(p => p.MentorPodrucja)
                    .ThenInclude(mp => mp.Mentor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Models.Podrucje podrucje)
        {
            _context.Podrucja.Add(podrucje);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Podrucje podrucje)
        {
            _context.Podrucja.Update(podrucje);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var podrucje = await _context.Podrucja.FindAsync(id);
            if (podrucje != null)
            {
                _context.Podrucja.Remove(podrucje);
                await _context.SaveChangesAsync();
            }
        }

        public  async Task<List<Models.Podrucje>> GetByVrstaDjelatnostiIdAsync(int djelatnostId)
        {
            return await _context.Podrucja
       .Where(p => p.VrstaDjelatnostiId == djelatnostId)
       .Include(p => p.VrstaDjelatnosti)
        .ThenInclude(vd => vd.Mentori)
       .Include(p => p.MentorPodrucja)
          .ThenInclude(mp => mp.Mentor)
       .ToListAsync();
        }
    }
}
