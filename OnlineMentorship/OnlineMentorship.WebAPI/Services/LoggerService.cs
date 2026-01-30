using DAL.Models;
using System;
using System.Threading.Tasks;

namespace DAL.Services
{
    public class LoggerService
    {
        private readonly OnlineMentorshipContext _context;

        public LoggerService(OnlineMentorshipContext context)
        {
            _context = context;
        }

        public async Task LogAsync(string level, string message)
        {
            var log = new Log
            {
                Timestamp = DateTime.Now,
                Level = level,
                Message = message
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
