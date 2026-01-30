// DAL/Repositories/Korisnici/KorisnikRepository.cs
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories.Korisnici;

public class KorisnikRepository : IKorisnikRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public KorisnikRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Korisnik> GetAll()
    {
        return _context.Korisnici
            .OrderBy(x => x.Email)
            .ToList();
    }

    public Korisnik? GetById(int id)
    {
        return _context.Korisnici.Find(id);
    }

    public void Add(Korisnik korisnik)
    {
        _context.Korisnici.Add(korisnik);
        _context.SaveChanges();
    }

    public void Update(Korisnik korisnik)
    {
        _context.Korisnici.Update(korisnik);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var user = _context.Korisnici
            .Include(u => u.Konzultacije)
            .FirstOrDefault(u => u.Id == id);

        if (user == null)
            return;

        if (user.Konzultacije != null && user.Konzultacije.Any())
            _context.Konzultacije.RemoveRange(user.Konzultacije);

        _context.Korisnici.Remove(user);
        _context.SaveChanges();
    }

    public Korisnik? GetByEmail(string email)
    {
        return _context.Korisnici.FirstOrDefault(x => x.Email == email);
    }

    public bool ExistsEmail(string email)
    {
        return _context.Korisnici.Any(x => x.Email == email);
    }
}
