// DAL/Repositories/Mentori/MentorRepository.cs
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories.Mentori;

public class MentorRepository : IMentorRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public MentorRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Mentor> GetAll()
    {
        return _context.Mentori
            .OrderBy(x => x.Prezime)
            .ThenBy(x => x.Ime)
            .ToList();
    }

    public IEnumerable<Mentor> GetAllWithRelations()
    {
        return _context.Mentori
            .Include(x => x.VrstaDjelatnosti)
            .OrderBy(x => x.Prezime)
            .ThenBy(x => x.Ime)
            .ToList();
    }

    public Mentor? GetById(int id)
    {
        return _context.Mentori
            .Include(x => x.VrstaDjelatnosti)
            .FirstOrDefault(x => x.Id == id);
    }

    public Mentor? GetDetails(int id)
    {
        return _context.Mentori
            .Include(x => x.VrstaDjelatnosti)
            .Include(x => x.MentorPodrucja)
                .ThenInclude(mp => mp.Podrucje)
            .FirstOrDefault(x => x.Id == id);
    }

    public void Add(Mentor mentor)
    {
        _context.Mentori.Add(mentor);
        _context.SaveChanges();
    }

    public void Update(Mentor mentor)
    {
        _context.Mentori.Update(mentor);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var mentor = _context.Mentori
            .Include(m => m.MentorPodrucja)
            .Include(m => m.Konzultacije)
            .FirstOrDefault(m => m.Id == id);

        if (mentor == null)
            return;

        // ukloni konzultacije mentora (FK je nullable, ali mi čistimo konzistentno)
        if (mentor.Konzultacije.Any())
            _context.Konzultacije.RemoveRange(mentor.Konzultacije);

        // ukloni M-N
        if (mentor.MentorPodrucja.Any())
            _context.MentorPodrucja.RemoveRange(mentor.MentorPodrucja);

        _context.Mentori.Remove(mentor);
        _context.SaveChanges();
    }

    public int Count(string? query, int? vrstaDjelatnostiId, int? podrucjeId)
    {
        var q = _context.Mentori.AsQueryable();

        if (vrstaDjelatnostiId.HasValue && vrstaDjelatnostiId.Value > 0)
            q = q.Where(m => m.VrstaDjelatnostiId == vrstaDjelatnostiId.Value);

        if (!string.IsNullOrWhiteSpace(query))
        {
            q = q.Where(m =>
                (m.Ime ?? "").Contains(query) ||
                (m.Prezime ?? "").Contains(query) ||
                (m.Email ?? "").Contains(query));
        }

        if (podrucjeId.HasValue && podrucjeId.Value > 0)
        {
            q = q.Where(m => _context.MentorPodrucja.Any(mp => mp.MentorId == m.Id && mp.PodrucjeId == podrucjeId.Value));
        }

        return q.Count();
    }

    public IEnumerable<Mentor> Search(string? query, int? vrstaDjelatnostiId, int? podrucjeId, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var q = _context.Mentori
            .Include(x => x.VrstaDjelatnosti)
            .AsQueryable();

        if (vrstaDjelatnostiId.HasValue && vrstaDjelatnostiId.Value > 0)
            q = q.Where(m => m.VrstaDjelatnostiId == vrstaDjelatnostiId.Value);

        if (!string.IsNullOrWhiteSpace(query))
        {
            q = q.Where(m =>
                (m.Ime ?? "").Contains(query) ||
                (m.Prezime ?? "").Contains(query) ||
                (m.Email ?? "").Contains(query));
        }

        if (podrucjeId.HasValue && podrucjeId.Value > 0)
        {
            q = q.Where(m => _context.MentorPodrucja.Any(mp => mp.MentorId == m.Id && mp.PodrucjeId == podrucjeId.Value));
        }

        return q
            .OrderBy(m => m.Prezime)
            .ThenBy(m => m.Ime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public IEnumerable<int> GetPodrucjeIdsForMentor(int mentorId)
    {
        return _context.MentorPodrucja
            .Where(x => x.MentorId == mentorId)
            .Select(x => x.PodrucjeId)
            .ToList();
    }

    public void DeleteAllPodrucjaForMentor(int mentorId)
    {
        var rows = _context.MentorPodrucja
            .Where(x => x.MentorId == mentorId)
            .ToList();

        if (!rows.Any())
            return;

        _context.MentorPodrucja.RemoveRange(rows);
        _context.SaveChanges();
    }

    public void SetPodrucjaForMentor(int mentorId, IEnumerable<int> podrucjeIds)
    {
        var set = new HashSet<int>(podrucjeIds ?? Enumerable.Empty<int>());

        var existing = _context.MentorPodrucja
            .Where(x => x.MentorId == mentorId)
            .ToList();

        var existingIds = existing.Select(x => x.PodrucjeId).ToHashSet();

        // remove
        var toRemove = existing.Where(x => !set.Contains(x.PodrucjeId)).ToList();
        if (toRemove.Any())
            _context.MentorPodrucja.RemoveRange(toRemove);

        // add new
        foreach (var pid in set)
        {
            if (!existingIds.Contains(pid))
            {
                _context.MentorPodrucja.Add(new MentorPodrucje
                {
                    MentorId = mentorId,
                    PodrucjeId = pid
                });
            }
        }

        _context.SaveChanges();
    }
}
