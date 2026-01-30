using DAL.Models;
using DAL.Repositories.Mentor;
using DAL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore; // za DbUpdateException
using System.Linq;                   // AsQueryable, Where, Skip, Take
using System.Threading.Tasks;

namespace OnlineMentorship.WebApi.Controllers
{
    public class CreateMentorDto
    {
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public string? Email { get; set; }
        public string? Lozinka { get; set; }
        public string? Opis { get; set; }
        public int VrstaDjelatnostiId { get; set; }
        public List<int>? PodrucjeIds { get; set; }
    }

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MentorController : ControllerBase
    {
        private readonly IMentorRepository _mentorRepository;
        private readonly LoggerService _logger;
        public MentorController(IMentorRepository mentorRepository, LoggerService logger)
        {
            _mentorRepository = mentorRepository;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var mentori = await _mentorRepository.GetAllAsync();

                var result = mentori.Select(m => new
                {
                    m.Id,
                    m.Ime,
                    m.Prezime,
                    Email = m.Email ?? "N/A",
                    VrstaDjelatnosti = m.VrstaDjelatnosti?.Naziv ?? "Nepoznata",
                    Podrucja = m.MentorPodrucja?.Select(mp => mp.Podrucje?.Naziv ?? "Nepoznato").ToList()
                }).ToList();

                await _logger.LogAsync("Info", $"Dohvaćeni svi mentori. Count={result.Count}.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Error", $"GREŠKA U GET /api/mentor: {ex.Message}");
                return Problem(title: "Došlo je do interne greške.", statusCode: 500);
            }
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var mentor = await _mentorRepository.GetByIdAsync(id);
                if (mentor == null)
                {
                    await _logger.LogAsync("Warning", $"Ne mogu pronaći mentora id={id}.");
                    return NotFound();
                }

                await _logger.LogAsync("Info", $"Dohvaćen mentor id={id}.");
                return Ok(mentor);
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Error", $"Greška u GET /api/mentor/{id}: {ex.Message}");
                return Problem(title: "Došlo je do interne greške.", statusCode: 500);
            }
        }

        // + paging: page, count  | + 400 na loše parametre | vraća X-Total-Count header
        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? ime,
            [FromQuery] int? vrstaId,
            [FromQuery] int? podrucjeId,
            [FromQuery] int page = 1,
            [FromQuery] int count = 10)
        {
            if (page < 1 || count < 1 || count > 100)
                return BadRequest("Neispravni parametri paginacije.");

            try
            {
                var mentori = await _mentorRepository.GetAllAsync();
                var filtered = mentori.AsQueryable();

                if (!string.IsNullOrEmpty(ime))
                    filtered = filtered.Where(m =>
                        m.Ime.Contains(ime, StringComparison.OrdinalIgnoreCase) ||
                        m.Prezime.Contains(ime, StringComparison.OrdinalIgnoreCase));

                if (vrstaId.HasValue)
                    filtered = filtered.Where(m => m.VrstaDjelatnostiId == vrstaId.Value);

                if (podrucjeId.HasValue)
                    filtered = filtered.Where(m => m.MentorPodrucja.Any(mp => mp.PodrucjeId == podrucjeId.Value));

                var total = filtered.Count();
                var items = filtered
                    .OrderBy(m => m.Ime).ThenBy(m => m.Prezime)
                    .Skip((page - 1) * count)
                    .Take(count)
                    .ToList();

                // ne diram shape response-a da ti ništa ne pukne; total stavljam u header
                Response.Headers["X-Total-Count"] = total.ToString();

                await _logger.LogAsync("Info",
                    $"Pretraga mentora: ime='{ime}', vrstaId={vrstaId}, podrucjeId={podrucjeId}, page={page}, count={count}, total={total}.");

                return Ok(items);
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Error", $"Greška u GET /api/mentor/search: {ex.Message}");
                return Problem(title: "Došlo je do interne greške.", statusCode: 500);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMentorDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Ime) || string.IsNullOrWhiteSpace(dto.Prezime))
                return BadRequest("Polja Ime i Prezime su obavezna.");

            try
            {
                var mentor = new Mentor
                {
                    Ime = dto.Ime,
                    Prezime = dto.Prezime,
                    Email = dto.Email,
                    Opis = dto.Opis,
                    VrstaDjelatnostiId = dto.VrstaDjelatnostiId,
                    MentorPodrucja = (dto.PodrucjeIds ?? new List<int>())
                        .Distinct()
                        .Select(pid => new MentorPodrucje { PodrucjeId = pid })
                        .ToList()
                };

                await _mentorRepository.AddAsync(mentor);
                await _logger.LogAsync("Info", $"Mentor {mentor.Ime} {mentor.Prezime} (id={mentor.Id}) kreiran.");

                return CreatedAtAction(nameof(Get), new { id = mentor.Id }, mentor);
            }
            catch (DbUpdateException ex)
            {
                await _logger.LogAsync("Error", $"Problem pri kreiranju mentora '{dto.Ime} {dto.Prezime}': {ex.Message}");
                return Problem(title: "Pogreška pri spremanju u bazu.", statusCode: 500);
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Error", $"Neočekivana greška pri kreiranju mentora: {ex.Message}");
                return Problem(title: "Došlo je do interne greške.", statusCode: 500);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Mentor mentor)
        {
            if (id != mentor?.Id) return BadRequest();

            try
            {
                var exists = await _mentorRepository.GetByIdAsync(id);
                if (exists == null)
                {
                    await _logger.LogAsync("Warning", $"Ne mogu ažurirati — mentor id={id} ne postoji.");
                    return NotFound();
                }

                await _mentorRepository.UpdateAsync(mentor);
                await _logger.LogAsync("Info", $"Mentor {mentor.Ime} {mentor.Prezime} (id={id}) ažuriran.");
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                await _logger.LogAsync("Error", $"Problem pri ažuriranju mentora id={id}: {ex.Message}");
                return Problem(title: "Pogreška pri spremanju u bazu.", statusCode: 500);
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Error", $"Neočekivana greška pri ažuriranju mentora id={id}: {ex.Message}");
                return Problem(title: "Došlo je do interne greške.", statusCode: 500);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var exists = await _mentorRepository.GetByIdAsync(id);
                if (exists == null)
                {
                    await _logger.LogAsync("Warning", $"Ne mogu obrisati — mentor id={id} ne postoji.");
                    return NotFound();
                }

                await _mentorRepository.DeleteAsync(id);
                await _logger.LogAsync("Warning", $"Mentor {id} obrisan.");
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                await _logger.LogAsync("Error", $"Problem pri brisanju mentora id={id}: {ex.Message}");
                // spec: “elegantno postupanje s greškama” kad postoje povezani entiteti
                return Problem(title: "Nije moguće obrisati zapis zbog povezanih podataka.", statusCode: 400);
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Error", $"Neočekivana greška pri brisanju mentora id={id}: {ex.Message}");
                return Problem(title: "Došlo je do interne greške.", statusCode: 500);
            }
        }
    }
}
