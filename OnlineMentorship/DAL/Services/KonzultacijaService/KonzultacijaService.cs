using DAL.Enums;
using DAL.Models;
using DAL.Repositories.Konzultacije;

public class KonzultacijaService : IKonzultacijaService
{
    private readonly IKonzultacijaRepository _repository;

    public KonzultacijaService(IKonzultacijaRepository repository)
    {
        _repository = repository;
    }

    public void Add(Konzultacija item) => _repository.Add(item);
    public void Delete(int id) => _repository.Delete(id);
    public IEnumerable<Konzultacija> GetAll() => _repository.GetAll();
    public Konzultacija? GetById(int id) => _repository.GetById(id);
    public IEnumerable<Konzultacija> GetForKorisnik(int korisnikId) => _repository.GetForKorisnik(korisnikId);
    public IEnumerable<Konzultacija> GetForMentor(int mentorId) => _repository.GetForMentor(mentorId);
    public bool IsMentorSlotTaken(int mentorId, DateTime datumVrijeme)
        => _repository.IsMentorSlotTaken(mentorId, datumVrijeme);
    public void Update(Konzultacija item) => _repository.Update(item);
    public void UpdateStatus(int id, Status status)
        => _repository.UpdateStatus(id, status);
}