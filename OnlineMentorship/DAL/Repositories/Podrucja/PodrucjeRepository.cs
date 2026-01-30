// DAL/Repositories/Podrucja/PodrucjeRepository.cs
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories.Podrucja;

public class PodrucjeRepository : IPodrucjeRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public PodrucjeRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Podrucje> GetAll()
    {
        return _context.Podrucja
            .OrderBy(x => x.Naziv)
            .ToList();
    }

    public IEnumerable<Podrucje> GetAllWithVrsta()
    {
        return _context.Podrucja
            .Include(x => x.VrstaDjelatnosti)
            .OrderBy(x => x.Naziv)
            .ToList();
    }

    public Podrucje? GetById(int id)
    {
        return _context.Podrucja
            .Include(x => x.VrstaDjelatnosti)
            .FirstOrDefault(x => x.Id == id);
    }

    public void Add(Podrucje podrucje)
    {
        _context.Podrucja.Add(podrucje);
        _context.SaveChanges();
    }

    public void Update(Podrucje podrucje)
    {
        _context.Podrucja.Update(podrucje);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var item = _context.Podrucja
            .Include(p => p.MentorPodrucja)
            .FirstOrDefault(p => p.Id == id);

        if (item == null)
            return;

        if (item.MentorPodrucja.Any())
            _context.MentorPodrucja.RemoveRange(item.MentorPodrucja);

        _context.Podrucja.Remove(item);
        _context.SaveChanges();
    }

    public IEnumerable<Podrucje> GetByVrstaDjelatnosti(int vrstaDjelatnostiId)
    {
        return _context.Podrucja
            .Where(x => x.VrstaDjelatnostiId == vrstaDjelatnostiId)
            .OrderBy(x => x.Naziv)
            .ToList();
    }

    public int Count(string? query, int? vrstaDjelatnostiId)
    {
        var q = _context.Podrucja.AsQueryable();

        if (vrstaDjelatnostiId.HasValue && vrstaDjelatnostiId.Value > 0)
            q = q.Where(x => x.VrstaDjelatnostiId == vrstaDjelatnostiId.Value);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(x => x.Naziv.Contains(query));

        return q.Count();
    }

    public IEnumerable<Podrucje> Search(string? query, int? vrstaDjelatnostiId, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var q = _context.Podrucja
            .Include(x => x.VrstaDjelatnosti)
            .AsQueryable();

        if (vrstaDjelatnostiId.HasValue && vrstaDjelatnostiId.Value > 0)
            q = q.Where(x => x.VrstaDjelatnostiId == vrstaDjelatnostiId.Value);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(x => x.Naziv.Contains(query));

        return q
            .OrderBy(x => x.Naziv)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
}
