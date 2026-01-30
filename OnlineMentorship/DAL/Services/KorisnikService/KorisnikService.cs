using DAL.Models;
using DAL.Repositories.Korisnici;
using DAL.Security;

namespace DAL.Services.KorisnikService;

public class KorisnikService : IKorisnikService
{
    private readonly IKorisnikRepository _repository;

    public KorisnikService(IKorisnikRepository repository)
    {
        _repository = repository;
    }

    public void Add(Korisnik item) => _repository.Add(item);

    public void Delete(int id) => _repository.Delete(id);

    public IEnumerable<Korisnik> GetAll() => _repository.GetAll();

    public Korisnik? GetByEmail(string email) => _repository.GetByEmail(email);

    public Korisnik? GetById(int id) => _repository.GetById(id);

    public void Update(Korisnik item) => _repository.Update(item);

    public bool ValidatePassword(Korisnik korisnik, string enteredPassword)
    {
        return PasswordHashProvider.ValidateStoredHash(enteredPassword, korisnik.Lozinka);
    }

    public void UpdatePassword(Korisnik korisnik, string newPassword)
    {
        korisnik.Lozinka = PasswordHashProvider.CreateStoredHash(newPassword);
    }
}
