// File: DAL/Services/MentorService/MentorService.cs
using DAL.Models;
using DAL.Repositories.Mentori;

namespace DAL.Services.MentorService;

public sealed class MentorService : IMentorService
{
    private readonly IMentorRepository _repository;

    public MentorService(IMentorRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Mentor>> GetAllAsync()
        => Task.FromResult(_repository.GetAllWithRelations().ToList());

    public Task<Mentor?> GetByIdAsync(int id)
        => Task.FromResult(_repository.GetById(id));

    public Task<Mentor?> GetDetailedAsync(int id)
        => Task.FromResult(_repository.GetDetails(id));

    public Task AddAsync(Mentor item)
    {
        _repository.Add(item);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Mentor item)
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