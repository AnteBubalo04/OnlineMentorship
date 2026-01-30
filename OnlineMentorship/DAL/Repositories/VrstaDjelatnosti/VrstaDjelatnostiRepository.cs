using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Repositories.VrstaDjelatnosti
{
    public class VrstaDjelatnostiRepository : IVrstaDjelatnostiRepository
    {
        private readonly OnlineMentorshipContext _context;

        public VrstaDjelatnostiRepository(OnlineMentorshipContext context)
        {
            _context = context;
        }

        public async Task<List<Models.VrstaDjelatnosti>> GetAllAsync()
        {
            return await _context.VrsteDjelatnosti
                .Include(v => v.Mentori)
                .ToListAsync();
        }

        public async Task<Models.VrstaDjelatnosti?> GetByIdAsync(int id)
        {
            return await _context.VrsteDjelatnosti
                .Include(v => v.Mentori)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task AddAsync(Models.VrstaDjelatnosti djelatnost)
        {
            _context.VrsteDjelatnosti.Add(djelatnost);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.VrstaDjelatnosti djelatnost)
        {
            _context.VrsteDjelatnosti.Update(djelatnost);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var djelatnost = await _context.VrsteDjelatnosti.FindAsync(id);
            if (djelatnost != null)
            {
                _context.VrsteDjelatnosti.Remove(djelatnost);
                await _context.SaveChangesAsync();
            }
        }
    }
}
