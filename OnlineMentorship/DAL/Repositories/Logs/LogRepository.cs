// File: DAL/Repositories/Logs/LogRepository.cs
using DAL.Models;

namespace DAL.Repositories.Logs;

public sealed class LogRepository : ILogRepository
{
    private readonly OnlineMentorshipDbContext _context;

    public LogRepository(OnlineMentorshipDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Log> GetLatest(int take)
    {
        if (take < 1) take = 50;

        return _context.Logs
            .OrderByDescending(l => l.Timestamp)
            .Take(take)
            .ToList();
    }

    public Log? GetById(int id) => _context.Logs.Find(id);

    public void Add(Log log)
    {
        _context.Logs.Add(log);
        _context.SaveChanges();
    }

    public int Count(string? query, string? level)
    {
        var q = _context.Logs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(level))
            q = q.Where(l => l.Level == level);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(l => l.Message.Contains(query));

        return q.Count();
    }

    public IEnumerable<Log> Search(string? query, string? level, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var q = _context.Logs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(level))
            q = q.Where(l => l.Level == level);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(l => l.Message.Contains(query));

        return q
            .OrderByDescending(l => l.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public void Delete(int id)
    {
        var log = _context.Logs.Find(id);
        if (log == null) return;

        _context.Logs.Remove(log);
        _context.SaveChanges();
    }

    public void DeleteOlderThanDays(int days)
    {
        if (days < 1) return;

        var cutoff = DateTime.UtcNow.AddDays(-days);

        var oldLogs = _context.Logs
            .Where(l => l.Timestamp < cutoff)
            .ToList();

        if (oldLogs.Count == 0) return;

        _context.Logs.RemoveRange(oldLogs);
        _context.SaveChanges();
    }
}