// DAL/Repositories/Mentori/IMentorRepository.cs
using DAL.Models;
using System.Collections.Generic;

namespace DAL.Repositories.Mentori;

public interface IMentorRepository
{
    IEnumerable<Mentor> GetAll();
    IEnumerable<Mentor> GetAllWithRelations();
    Mentor? GetById(int id);
    Mentor? GetDetails(int id);

    void Add(Mentor mentor);
    void Update(Mentor mentor);
    void Delete(int id);

    IEnumerable<Mentor> Search(string? query, int? vrstaDjelatnostiId, int? podrucjeId, int page, int pageSize);
    int Count(string? query, int? vrstaDjelatnostiId, int? podrucjeId);

    // M-N Mentor <-> Podrucje
    IEnumerable<int> GetPodrucjeIdsForMentor(int mentorId);
    void SetPodrucjaForMentor(int mentorId, IEnumerable<int> podrucjeIds);
    void DeleteAllPodrucjaForMentor(int mentorId);
}
