using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MentorPodrucjeRepository : IMentorPodrucjeRepository
    {
        private readonly AppDbContext _context;

        public MentorPodrucjeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MentorPodrucje>> GetAllAsync()
        {
            return await _context.MentorPodrucje
                .Include(mp => mp.Mentor)
                .Include(mp => mp.Podrucje)
                .ToListAsync();
        }

        public async Task<MentorPodrucje> GetByIdAsync(int mentorId, int podrucjeId)
        {
            return await _context.MentorPodrucje
                .Include(mp => mp.Mentor)
                .Include(mp => mp.Podrucje)
                .FirstOrDefaultAsync(mp => mp.MentorId == mentorId && mp.PodrucjeId == podrucjeId);
        }

        public async Task<IEnumerable<Podrucje>> GetPodrucjaByMentorIdAsync(int mentorId)
        {
            return await _context.MentorPodrucje
                .Where(mp => mp.MentorId == mentorId)
                .Include(mp => mp.Podrucje)
                .Select(mp => mp.Podrucje)
                .ToListAsync();
        }

        public async Task<IEnumerable<Mentor>> GetMentoriByPodrucjeIdAsync(int podrucjeId)
        {
            return await _context.MentorPodrucje
                .Where(mp => mp.PodrucjeId == podrucjeId)
                .Include(mp => mp.Mentor)
                .Select(mp => mp.Mentor)
                .ToListAsync();
        }

        public async Task AddAsync(MentorPodrucje mentorPodrucje)
        {
            _context.MentorPodrucje.Add(mentorPodrucje);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MentorPodrucje mentorPodrucje)
        {
            _context.MentorPodrucje.Update(mentorPodrucje);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int mentorId, int podrucjeId)
        {
            var entity = await _context.MentorPodrucje
                .FirstOrDefaultAsync(mp => mp.MentorId == mentorId && mp.PodrucjeId == podrucjeId);

            if (entity != null)
            {
                _context.MentorPodrucje.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
