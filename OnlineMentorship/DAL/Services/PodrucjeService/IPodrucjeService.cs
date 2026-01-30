using DAL.Models;

namespace DAL.Services.PodrucjeService;

public interface IPodrucjeService
{
    IEnumerable<Podrucje> GetAll();
    Podrucje? GetById(int id);
    void Add(Podrucje item);
    void Update(Podrucje item);
    void Delete(int id);

    IEnumerable<Podrucje> GetByVrstaDjelatnostiId(int djelatnostId);
}
