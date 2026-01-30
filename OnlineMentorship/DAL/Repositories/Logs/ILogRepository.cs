// File: DAL/Repositories/Logs/ILogRepository.cs
using DAL.Models;

namespace DAL.Repositories.Logs;

public interface ILogRepository
{
    IEnumerable<Log> GetLatest(int take);
    Log? GetById(int id);
    void Add(Log log);

    IEnumerable<Log> Search(string? query, string? level, int page, int pageSize);
    int Count(string? query, string? level);

    void Delete(int id);
    void DeleteOlderThanDays(int days);
}