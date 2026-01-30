using DAL.Models;
using DAL.Repositories.Korisnik;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace OnlineMentorship.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KorisnikController : ControllerBase
    {
        private readonly IKorisnikRepository _korisnikRepository;

        public KorisnikController(IKorisnikRepository korisnikRepository)
        {
            _korisnikRepository = korisnikRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var korisnici = await _korisnikRepository.GetAllAsync();
            return Ok(korisnici);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var korisnik = await _korisnikRepository.GetByIdAsync(id);
            if (korisnik == null) return NotFound();
            return Ok(korisnik);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Korisnik korisnik)
        {
            await _korisnikRepository.AddAsync(korisnik);
            return CreatedAtAction(nameof(Get), new { id = korisnik.Id }, korisnik);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Korisnik korisnik)
        {
            if (id != korisnik.Id) return BadRequest();
            await _korisnikRepository.UpdateAsync(korisnik);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _korisnikRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
