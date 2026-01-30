// File: DAL/Services/MentorService/IMentorService.cs
using DAL.Models;

namespace DAL.Services.MentorService;

public interface IMentorService
{
    Task<List<Mentor>> GetAllAsync();
    Task<Mentor?> GetByIdAsync(int id);
    Task AddAsync(Mentor item);
    Task UpdateAsync(Mentor item);
    Task DeleteAsync(int id);

    Task<Mentor?> GetDetailedAsync(int id);
}