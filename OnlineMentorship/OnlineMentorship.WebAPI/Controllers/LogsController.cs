using DAL.Models;
using DAL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineMentorship.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly OnlineMentorshipContext _context;

        public LogsController(OnlineMentorshipContext context)
        {
            _context = context;
        }

        [HttpGet("get/{n}")]
        public async Task<IActionResult> GetLastN(int n)
        {
            var logs = await _context.Logs
                .OrderByDescending(l => l.Timestamp)
                .Take(n)
                .ToListAsync();
            return Ok(logs);
        }

        [HttpGet("count")]
        public async Task<IActionResult> Count()
        {
            var count = await _context.Logs.CountAsync();
            return Ok(count);
        }
    }
}
