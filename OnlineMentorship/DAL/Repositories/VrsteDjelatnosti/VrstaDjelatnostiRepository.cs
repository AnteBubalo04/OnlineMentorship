// File: DAL/Repositories/VrsteDjelatnosti/VrstaDjelatnostiRepository.cs
using DAL.Models;

namespace DAL.Repositories.VrsteDjelatnosti;

public sealed class VrstaDjelatnostiRepository : IVrstaDjelatnostiRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public VrstaDjelatnostiRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<VrstaDjelatnosti> GetAll()
        => _context.VrsteDjelatnosti
            .OrderBy(x => x.Naziv)
            .ToList();

    public VrstaDjelatnosti? GetById(int id)
        => _context.VrsteDjelatnosti.Find(id);

    public void Add(VrstaDjelatnosti item)
    {
        _context.VrsteDjelatnosti.Add(item);
        _context.SaveChanges();
    }

    public void Update(VrstaDjelatnosti item)
    {
        _context.VrsteDjelatnosti.Update(item);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = _context.VrsteDjelatnosti.Find(id);
        if (entity == null) return;

        _context.VrsteDjelatnosti.Remove(entity);
        _context.SaveChanges();
    }
}