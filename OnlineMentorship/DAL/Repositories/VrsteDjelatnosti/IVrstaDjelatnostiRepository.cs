// File: DAL/Repositories/VrsteDjelatnosti/IVrstaDjelatnostiRepository.cs
using DAL.Models;

namespace DAL.Repositories.VrsteDjelatnosti;

public interface IVrstaDjelatnostiRepository
{
    IEnumerable<VrstaDjelatnosti> GetAll();
    VrstaDjelatnosti? GetById(int id);
    void Add(VrstaDjelatnosti item);
    void Update(VrstaDjelatnosti item);
    void Delete(int id);
}