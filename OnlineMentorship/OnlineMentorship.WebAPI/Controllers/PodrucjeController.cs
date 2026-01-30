using DAL.Models;
using DAL.Repositories.Podrucje;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace OnlineMentorship.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PodrucjeController : ControllerBase
    {
        private readonly IPodrucjeRepository _repo;

        public PodrucjeController(IPodrucjeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("Djelatnost/{djelatnostId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByDjelatnostId(int djelatnostId)
        {
            var podrucja = await _repo.GetByVrstaDjelatnostiIdAsync(djelatnostId);
            return Ok(podrucja);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var podrucja = await _repo.GetAllAsync();
            return Ok(podrucja);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Get(int id)
        {
            var podrucje = await _repo.GetByIdAsync(id);
            if (podrucje == null) return NotFound();
            return Ok(podrucje);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Podrucje podrucje)
        {
            await _repo.AddAsync(podrucje);
            return CreatedAtAction(nameof(Get), new { id = podrucje.Id }, podrucje);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Podrucje podrucje)
        {
            if (id != podrucje.Id) return BadRequest();
            await _repo.UpdateAsync(podrucje);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}
