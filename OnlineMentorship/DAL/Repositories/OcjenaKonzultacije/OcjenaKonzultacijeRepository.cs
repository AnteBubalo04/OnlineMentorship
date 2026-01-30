using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAL.Models;

namespace DAL.Models
{
    public class OcjenaKonzultacijeRepository : IOcjenaKonzultacijeRepository
    {
        private readonly OnlineMentorshipContext _context;

        public OcjenaKonzultacijeRepository(OnlineMentorshipContext context)
        {
            _context = context;
        }

        public async Task<List<OcjenaKonzultacije>> GetAllAsync()
        {
            return await _context.OcjeneKonzultacija
                .Include(o => o.Konzultacija)
                .ToListAsync();
        }

        public async Task<OcjenaKonzultacije?> GetByIdAsync(int id)
        {
            return await _context.OcjeneKonzultacija
                .Include(o => o.Konzultacija)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task AddAsync(OcjenaKonzultacije ocjena)
        {
            _context.OcjeneKonzultacija.Add(ocjena);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OcjenaKonzultacije ocjena)
        {
            _context.OcjeneKonzultacija.Update(ocjena);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ocjena = await _context.OcjeneKonzultacija.FindAsync(id);
            if (ocjena != null)
            {
                _context.OcjeneKonzultacija.Remove(ocjena);
                await _context.SaveChangesAsync();
            }
        }
    }
}
