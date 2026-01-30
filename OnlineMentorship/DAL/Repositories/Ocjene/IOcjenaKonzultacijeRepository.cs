// DAL/Repositories/Ocjene/IOcjenaKonzultacijeRepository.cs
using DAL.Models;
using System.Collections.Generic;

namespace DAL.Repositories.Ocjene;

public interface IOcjenaKonzultacijeRepository
{
    IEnumerable<OcjenaKonzultacije> GetAll();
    OcjenaKonzultacije? GetById(int id);
    OcjenaKonzultacije? GetByKonzultacijaId(int konzultacijaId);

    int Add(OcjenaKonzultacije ocjena);
    void Update(OcjenaKonzultacije ocjena);
    void Delete(int id);

    int Count(string? query, int? ocjenaValue);
    IEnumerable<OcjenaKonzultacije> Search(string? query, int? ocjenaValue, int page, int pageSize);
}
