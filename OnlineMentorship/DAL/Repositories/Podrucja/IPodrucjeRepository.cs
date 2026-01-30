// DAL/Repositories/Podrucja/IPodrucjeRepository.cs
using DAL.Models;
using System.Collections.Generic;

namespace DAL.Repositories.Podrucja;

public interface IPodrucjeRepository
{
    IEnumerable<Podrucje> GetAll();
    IEnumerable<Podrucje> GetAllWithVrsta();
    Podrucje? GetById(int id);

    void Add(Podrucje podrucje);
    void Update(Podrucje podrucje);
    void Delete(int id);

    IEnumerable<Podrucje> GetByVrstaDjelatnosti(int vrstaDjelatnostiId);

    IEnumerable<Podrucje> Search(string? query, int? vrstaDjelatnostiId, int page, int pageSize);
    int Count(string? query, int? vrstaDjelatnostiId);
}
