// File: DAL/Services/LogService/LogsService.cs
using DAL.Models;
using DAL.Repositories.Logs;

namespace DAL.Services.LogService;

public sealed class LogsService : ILogsService
{
    private readonly ILogRepository _repository;

    public LogsService(ILogRepository repository)
    {
        _repository = repository;
    }

    public Task LogAsync(string level, string message)
    {
        _repository.Add(new Log
        {
            Level = level,
            Message = message,
            Timestamp = DateTime.UtcNow
        });

        return Task.CompletedTask;
    }

    public Task<List<Log>> GetLatestLogsAsync(int count)
        => Task.FromResult(_repository.GetLatest(count).ToList());

    public Task<int> GetLogCountAsync()
        => Task.FromResult(_repository.Count(null, null));

    public Task<List<Log>> SearchAsync(string? query, string? level, int page, int pageSize)
        => Task.FromResult(_repository.Search(query, level, page, pageSize).ToList());

    public Task<int> CountAsync(string? query, string? level)
        => Task.FromResult(_repository.Count(query, level));

    public Task DeleteAsync(int id)
    {
        _repository.Delete(id);
        return Task.CompletedTask;
    }

    public Task DeleteOlderThanDaysAsync(int days)
    {
        _repository.DeleteOlderThanDays(days);
        return Task.CompletedTask;
    }
}