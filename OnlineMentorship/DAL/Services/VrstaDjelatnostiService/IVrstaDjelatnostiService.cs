// File: DAL/Services/VrstaDjelatnostiService/IVrstaDjelatnostiService.cs
using DAL.Models;

namespace DAL.Services.VrstaDjelatnostiService;

public interface IVrstaDjelatnostiService
{
    Task<List<VrstaDjelatnosti>> GetAllAsync();
    Task<VrstaDjelatnosti?> GetByIdAsync(int id);
    Task AddAsync(VrstaDjelatnosti item);
    Task UpdateAsync(VrstaDjelatnosti item);
    Task DeleteAsync(int id);
}