using DAL.Models;

namespace DAL.Services.OcjenaKonzultacijeService;

public interface IOcjenaKonzultacijeService
{
    IEnumerable<OcjenaKonzultacije> GetAll();
    OcjenaKonzultacije? GetById(int id);
    void Add(OcjenaKonzultacije item);
    void Update(OcjenaKonzultacije item);
    void Delete(int id);

    OcjenaKonzultacije? GetByKonzultacijaId(int konzultacijaId);
}
