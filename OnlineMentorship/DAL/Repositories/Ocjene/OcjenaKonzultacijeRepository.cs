// DAL/Repositories/Ocjene/OcjenaKonzultacijeRepository.cs
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories.Ocjene;

public class OcjenaKonzultacijeRepository : IOcjenaKonzultacijeRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public OcjenaKonzultacijeRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<OcjenaKonzultacije> GetAll()
    {
        return _context.OcjeneKonzultacija
            .OrderByDescending(x => x.Id)
            .ToList();
    }

    public OcjenaKonzultacije? GetById(int id)
    {
        return _context.OcjeneKonzultacija.Find(id);
    }

    public OcjenaKonzultacije? GetByKonzultacijaId(int konzultacijaId)
    {
        return _context.OcjeneKonzultacija
            .FirstOrDefault(x => x.KonzultacijaId == konzultacijaId);
    }

    public int Add(OcjenaKonzultacije ocjena)
    {
        _context.OcjeneKonzultacija.Add(ocjena);
        _context.SaveChanges();
        return ocjena.Id;
    }

    public void Update(OcjenaKonzultacije ocjena)
    {
        _context.OcjeneKonzultacija.Update(ocjena);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var item = _context.OcjeneKonzultacija.Find(id);
        if (item == null)
            return;

        _context.OcjeneKonzultacija.Remove(item);
        _context.SaveChanges();
    }

    public int Count(string? query, int? ocjenaValue)
    {
        var q = _context.OcjeneKonzultacija.AsQueryable();

        if (ocjenaValue.HasValue)
            q = q.Where(x => x.Ocjena == ocjenaValue.Value);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(x => (x.Komentar ?? "").Contains(query));

        return q.Count();
    }

    public IEnumerable<OcjenaKonzultacije> Search(string? query, int? ocjenaValue, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var q = _context.OcjeneKonzultacija
            .Include(x => x.Konzultacija)
            .AsQueryable();

        if (ocjenaValue.HasValue)
            q = q.Where(x => x.Ocjena == ocjenaValue.Value);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(x => (x.Komentar ?? "").Contains(query));

        return q
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
}
