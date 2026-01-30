// DAL/Repositories/Konzultacije/KonzultacijaRepository.cs
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories.Konzultacije;

public class KonzultacijaRepository : IKonzultacijaRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public KonzultacijaRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Konzultacija> GetAll()
    {
        return _context.Konzultacije
            .OrderByDescending(x => x.DatumVrijeme ?? DateTime.MinValue)
            .ToList();
    }

    public Konzultacija? GetById(int id)
    {
        return _context.Konzultacije.Find(id);
    }

    public Konzultacija? GetDetails(int id)
    {
        return _context.Konzultacije
            .Include(x => x.Korisnik)
            .Include(x => x.Mentor)
            .Include(x => x.Ocjene)
            .FirstOrDefault(x => x.Id == id);
    }

    public IEnumerable<Konzultacija> GetByKorisnik(int korisnikId)
    {
        return _context.Konzultacije
            .Where(x => x.KorisnikId == korisnikId)
            .OrderByDescending(x => x.DatumVrijeme ?? DateTime.MinValue)
            .ToList();
    }

    public IEnumerable<Konzultacija> GetByMentor(int mentorId)
    {
        return _context.Konzultacije
            .Where(x => x.MentorId == mentorId)
            .OrderByDescending(x => x.DatumVrijeme ?? DateTime.MinValue)
            .ToList();
    }

    public int Add(Konzultacija konzultacija)
    {
        _context.Konzultacije.Add(konzultacija);
        _context.SaveChanges();
        return konzultacija.Id;
    }

    public void Update(Konzultacija konzultacija)
    {
        _context.Konzultacije.Update(konzultacija);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var item = _context.Konzultacije
            .Include(x => x.Ocjene)
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return;

        if (item.Ocjene.Any())
            _context.OcjeneKonzultacija.RemoveRange(item.Ocjene);

        _context.Konzultacije.Remove(item);
        _context.SaveChanges();
    }

    public int Count(int? korisnikId, int? mentorId, int? status, DateTime? from, DateTime? to)
    {
        var q = _context.Konzultacije.AsQueryable();

        if (korisnikId.HasValue && korisnikId.Value > 0)
            q = q.Where(x => x.KorisnikId == korisnikId.Value);

        if (mentorId.HasValue && mentorId.Value > 0)
            q = q.Where(x => x.MentorId == mentorId.Value);

        if (status.HasValue)
            q = q.Where(x => x.Status == status.Value);

        if (from.HasValue)
            q = q.Where(x => x.DatumVrijeme.HasValue && x.DatumVrijeme.Value >= from.Value);

        if (to.HasValue)
            q = q.Where(x => x.DatumVrijeme.HasValue && x.DatumVrijeme.Value <= to.Value);

        return q.Count();
    }

    public IEnumerable<Konzultacija> Search(int? korisnikId, int? mentorId, int? status, DateTime? from, DateTime? to, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var q = _context.Konzultacije
            .Include(x => x.Korisnik)
            .Include(x => x.Mentor)
            .AsQueryable();

        if (korisnikId.HasValue && korisnikId.Value > 0)
            q = q.Where(x => x.KorisnikId == korisnikId.Value);

        if (mentorId.HasValue && mentorId.Value > 0)
            q = q.Where(x => x.MentorId == mentorId.Value);

        if (status.HasValue)
            q = q.Where(x => x.Status == status.Value);

        if (from.HasValue)
            q = q.Where(x => x.DatumVrijeme.HasValue && x.DatumVrijeme.Value >= from.Value);

        if (to.HasValue)
            q = q.Where(x => x.DatumVrijeme.HasValue && x.DatumVrijeme.Value <= to.Value);

        return q
            .OrderByDescending(x => x.DatumVrijeme ?? DateTime.MinValue)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
}
