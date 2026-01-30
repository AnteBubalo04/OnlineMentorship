// DAL/Repositories/Konzultacije/IKonzultacijaRepository.cs
using DAL.Models;
using System;
using System.Collections.Generic;

namespace DAL.Repositories.Konzultacije;

public interface IKonzultacijaRepository
{
    IEnumerable<Konzultacija> GetAll();
    Konzultacija? GetById(int id);
    Konzultacija? GetDetails(int id);

    IEnumerable<Konzultacija> GetByKorisnik(int korisnikId);
    IEnumerable<Konzultacija> GetByMentor(int mentorId);

    int Add(Konzultacija konzultacija);
    void Update(Konzultacija konzultacija);
    void Delete(int id);

    IEnumerable<Konzultacija> Search(int? korisnikId, int? mentorId, int? status, DateTime? from, DateTime? to, int page, int pageSize);
    int Count(int? korisnikId, int? mentorId, int? status, DateTime? from, DateTime? to);
}
