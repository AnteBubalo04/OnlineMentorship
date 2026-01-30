using DAL.Enums;
using DAL.Models;

public interface IKonzultacijaService
{
    IEnumerable<Konzultacija> GetAll();
    Konzultacija? GetById(int id);
    void Add(Konzultacija item);
    void Update(Konzultacija item);
    void Delete(int id);

    IEnumerable<Konzultacija> GetForMentor(int mentorId);
    IEnumerable<Konzultacija> GetForKorisnik(int korisnikId);
    void UpdateStatus(int id, Status status);
    bool IsMentorSlotTaken(int mentorId, DateTime datumVrijeme);
}