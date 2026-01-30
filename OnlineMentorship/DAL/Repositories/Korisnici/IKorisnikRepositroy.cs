// DAL/Repositories/Korisnici/IKorisnikRepository.cs
using DAL.Models;
using System.Collections.Generic;

namespace DAL.Repositories.Korisnici;

public interface IKorisnikRepository
{
    IEnumerable<Korisnik> GetAll();
    Korisnik? GetById(int id);
    void Add(Korisnik korisnik);
    void Update(Korisnik korisnik);
    void Delete(int id);

    Korisnik? GetByEmail(string email);
    bool ExistsEmail(string email);
}
