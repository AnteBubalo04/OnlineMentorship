using DAL.Models;
using DAL.Repositories.VrstaDjelatnosti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace OnlineMentorship.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VrstaDjelatnostiController : ControllerBase
    {
        private readonly IVrstaDjelatnostiRepository _repo;

        public VrstaDjelatnostiController(IVrstaDjelatnostiRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        [AllowAnonymous] 
        public async Task<IActionResult> GetAll()
        {
            var items = await _repo.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] VrstaDjelatnosti vrsta)
        {
            await _repo.AddAsync(vrsta);
            return CreatedAtAction(nameof(GetById), new { id = vrsta.Id }, vrsta);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] VrstaDjelatnosti vrsta)
        {
            if (id != vrsta.Id)
                return BadRequest();

            await _repo.UpdateAsync(vrsta);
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
