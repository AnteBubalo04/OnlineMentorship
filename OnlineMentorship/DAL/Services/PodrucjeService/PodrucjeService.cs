using DAL.Models;
using DAL.Repositories.Podrucja;

namespace DAL.Services.PodrucjeService;

public class PodrucjeService : IPodrucjeService
{
    private readonly IPodrucjeRepository _repository;

    public PodrucjeService(IPodrucjeRepository repository)
    {
        _repository = repository;
    }

    public void Add(Podrucje item) => _repository.Add(item);

    public void Delete(int id) => _repository.Delete(id);

    public IEnumerable<Podrucje> GetAll() => _repository.GetAll();

    public Podrucje? GetById(int id) => _repository.GetById(id);

    public IEnumerable<Podrucje> GetByVrstaDjelatnostiId(int djelatnostId) => _repository.GetByVrstaDjelatnostiId(djelatnostId);

    public void Update(Podrucje item) => _repository.Update(item);
}
