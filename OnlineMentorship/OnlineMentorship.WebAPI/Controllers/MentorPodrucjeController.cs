using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace OnlineMentorship.WebApi.Controllers
{
    [Authorize(Roles = "Mentor")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MentorPodrucjeController : ControllerBase
    {
        private readonly IMentorPodrucjeRepository _repo;

        public MentorPodrucjeController(IMentorPodrucjeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _repo.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{mentorId}/{podrucjeId}")]
        public async Task<IActionResult> Get(int mentorId, int podrucjeId)
        {
            var item = await _repo.GetByIdAsync(mentorId, podrucjeId);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MentorPodrucje mentorPodrucje)
        {
            await _repo.AddAsync(mentorPodrucje);
            return CreatedAtAction(nameof(Get), new { mentorId = mentorPodrucje.MentorId, podrucjeId = mentorPodrucje.PodrucjeId }, mentorPodrucje);
        }

        [HttpPut("{mentorId}/{podrucjeId}")]
        public async Task<IActionResult> Update(int mentorId, int podrucjeId, [FromBody] MentorPodrucje mentorPodrucje)
        {
            if (mentorId != mentorPodrucje.MentorId || podrucjeId != mentorPodrucje.PodrucjeId)
                return BadRequest();

            await _repo.UpdateAsync(mentorPodrucje);
            return NoContent();
        }

        [HttpDelete("{mentorId}/{podrucjeId}")]
        public async Task<IActionResult> Delete(int mentorId, int podrucjeId)
        {
            await _repo.DeleteAsync(mentorId, podrucjeId);
            return NoContent();
        }
    }
}
