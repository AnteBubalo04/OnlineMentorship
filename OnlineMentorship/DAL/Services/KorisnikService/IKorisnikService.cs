using DAL.Models;

namespace DAL.Services.KorisnikService;

public interface IKorisnikService
{
    IEnumerable<Korisnik> GetAll();
    Korisnik? GetById(int id);
    void Add(Korisnik item);
    void Update(Korisnik item);
    void Delete(int id);

    Korisnik? GetByEmail(string email);
    bool ValidatePassword(Korisnik korisnik, string enteredPassword);
    void UpdatePassword(Korisnik korisnik, string newPassword);
}
