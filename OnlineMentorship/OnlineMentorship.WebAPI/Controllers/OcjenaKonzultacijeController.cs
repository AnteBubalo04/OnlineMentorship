using DAL.Enums;
using DAL.Models;
using DAL.Repositories.Konzultacija;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineMentorship.WebApi.Services.Email; 
using System.Threading.Tasks;

namespace OnlineMentorship.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OcjenaKonzultacijeController : ControllerBase
    {
        private readonly IOcjenaKonzultacijeRepository _repo;
        private readonly IKonzultacijaRepository _konzultacijaRepo;
        private readonly EmailService _emailService;

        public OcjenaKonzultacijeController(
            IOcjenaKonzultacijeRepository repo,
            IKonzultacijaRepository konzultacijaRepo,
            EmailService emailService) 
        {
            _repo = repo;
            _konzultacijaRepo = konzultacijaRepo;
            _emailService = emailService; 
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ocjene = await _repo.GetAllAsync();
            return Ok(ocjene);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var ocjena = await _repo.GetByIdAsync(id);
            if (ocjena == null) return NotFound();
            return Ok(ocjena);
        }

        [Authorize(Roles = "Korisnik")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OcjenaKonzultacije ocjena)
        {
            var konzultacija = await _konzultacijaRepo.GetByIdAsync(ocjena.KonzultacijaId);
            if (konzultacija == null)
                return BadRequest("Konzultacija ne postoji.");

            if (konzultacija.Status != Status.Odrzano)
                return BadRequest("Konzultaciju je moguće ocijeniti tek nakon što bude održana.");

            konzultacija.Ocjena = ocjena;
            await _repo.AddAsync(ocjena);

          
            var mentor = konzultacija.Mentor;
            if (mentor != null && !string.IsNullOrWhiteSpace(mentor.Email))
            {
                string subject = "Nova ocjena za konzultaciju";
                string body = $"Poštovani {mentor.Ime} {mentor.Prezime},\n\n" +
                              $"Primili ste novu ocjenu za održanu konzultaciju.\n" +
                              $"Ocjena: {ocjena.Ocjena}/5\n" +
                              $"Komentar: {ocjena.Komentar ?? "(nema komentara)"}\n\n" +
                              $"Online Mentorship tim";

                await _emailService.SendOcjenaEmail(
    konzultacija.Mentor.Email,
    konzultacija.Korisnik.Ime + " " + konzultacija.Korisnik.Prezime,
    ocjena.Ocjena,
    ocjena.Komentar
);

            }

            return CreatedAtAction(nameof(Get), new { id = ocjena.Id }, ocjena);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] OcjenaKonzultacije ocjena)
        {
            if (id != ocjena.Id) return BadRequest();
            await _repo.UpdateAsync(ocjena);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}
