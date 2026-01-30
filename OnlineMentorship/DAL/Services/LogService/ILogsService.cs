// File: DAL/Services/LogService/ILogsService.cs
using DAL.Models;

namespace DAL.Services.LogService;

public interface ILogsService
{
    Task LogAsync(string level, string message);

    Task<List<Log>> GetLatestLogsAsync(int count);
    Task<int> GetLogCountAsync();

    Task<List<Log>> SearchAsync(string? query, string? level, int page, int pageSize);
    Task<int> CountAsync(string? query, string? level);

    Task DeleteAsync(int id);
    Task DeleteOlderThanDaysAsync(int days);
}