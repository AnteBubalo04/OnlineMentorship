using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Repositories.Mentor
{
    public class MentorRepository : IMentorRepository
    {
        private readonly OnlineMentorshipContext _context;

        public MentorRepository(OnlineMentorshipContext context)
        {
            _context = context;
        }

        public async Task<List<Models.Mentor>> GetAllAsync()
        {
            var mentori = await _context.Mentori
                .Include(m => m.VrstaDjelatnosti)
                .Include(m => m.MentorPodrucja)
                    .ThenInclude(mp => mp.Podrucje)
                .ToListAsync();

            foreach (var mentor in mentori)
            {
                mentor.Podrucja = mentor.MentorPodrucja
                    .Where(mp => mp.Podrucje != null)
                    .Select(mp => mp.Podrucje)
                    .ToList();
            }

            return mentori;
        }

        public async Task<Models.Mentor?> GetByIdAsync(int id)
        {
            return await _context.Mentori
                .Include(m => m.VrstaDjelatnosti)
                .Include(m => m.MentorPodrucja)
                    .ThenInclude(mp => mp.Podrucje)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddAsync(Models.Mentor mentor)
        {
            _context.Mentori.Add(mentor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Mentor mentor)
        {
            _context.Mentori.Update(mentor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var mentor = await _context.Mentori
                .Include(m => m.MentorPodrucja)
                .Include(m => m.Konzultacije)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mentor != null)
            {
                if (mentor.MentorPodrucja != null && mentor.MentorPodrucja.Any())
                    _context.MentorPodrucja.RemoveRange(mentor.MentorPodrucja);

                if (mentor.Konzultacije != null && mentor.Konzultacije.Any())
                    _context.Konzultacije.RemoveRange(mentor.Konzultacije);

                _context.Mentori.Remove(mentor);
                await _context.SaveChangesAsync();
            }
        }
    }
}
