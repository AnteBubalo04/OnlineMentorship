using DAL.Models;
using DAL.Repositories.OcjeneKonzultacija;

namespace DAL.Services.OcjenaKonzultacijeService;

public class OcjenaKonzultacijeService : IOcjenaKonzultacijeService
{
    private readonly IOcjenaKonzultacijeRepository _repository;

    public OcjenaKonzultacijeService(IOcjenaKonzultacijeRepository repository)
    {
        _repository = repository;
    }

    public void Add(OcjenaKonzultacije item) => _repository.Add(item);

    public void Delete(int id) => _repository.Delete(id);

    public IEnumerable<OcjenaKonzultacije> GetAll() => _repository.GetAll();

    public OcjenaKonzultacije? GetById(int id) => _repository.GetById(id);

    public OcjenaKonzultacije? GetByKonzultacijaId(int konzultacijaId) => _repository.GetByKonzultacijaId(konzultacijaId);

    public void Update(OcjenaKonzultacije item) => _repository.Update(item);
}
