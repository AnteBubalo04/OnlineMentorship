// File: DAL/Services/VrstaDjelatnostiService/VrstaDjelatnostiService.cs
using DAL.Models;
using DAL.Repositories.VrsteDjelatnosti;

namespace DAL.Services.VrstaDjelatnostiService;

public sealed class VrstaDjelatnostiService : IVrstaDjelatnostiService
{
    private readonly IVrstaDjelatnostiRepository _repository;

    public VrstaDjelatnostiService(IVrstaDjelatnostiRepository repository)
    {
        _repository = repository;
    }

    public Task<List<VrstaDjelatnosti>> GetAllAsync()
        => Task.FromResult(_repository.GetAll().ToList());

    public Task<VrstaDjelatnosti?> GetByIdAsync(int id)
        => Task.FromResult(_repository.GetById(id));

    public Task AddAsync(VrstaDjelatnosti item)
    {
        _repository.Add(item);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(VrstaDjelatnosti item)
    {
        _repository.Update(item);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _repository.Delete(id);
        return Task.CompletedTask;
    }
}