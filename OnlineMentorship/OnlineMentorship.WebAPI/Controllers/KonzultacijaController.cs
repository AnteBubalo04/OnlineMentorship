using System.Security.Claims;
using DAL.Enums;
using DAL.Models;
using DAL.Repositories.Konzultacija;
using DAL.Repositories.Korisnik;
using DAL.Repositories.Mentor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineMentorship.WebAPI.DTOs.Konzultacija;
using OnlineMentorship.WebApi.DTOs.Konzultacija;
using OnlineMentorship.WebApi.Services.Email;

namespace OnlineMentorship.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KonzultacijaController : ControllerBase
    {
        private readonly IKonzultacijaRepository _repo;
        private readonly IMentorRepository _mentorRepo;
        private readonly IKorisnikRepository _korisnikRepo;
        private readonly EmailService _emailService;

        public KonzultacijaController(
            IKonzultacijaRepository repo,
            IMentorRepository mentorRepo,
            IKorisnikRepository korisnikRepo,
            EmailService emailService)
        {
            _repo = repo;
            _mentorRepo = mentorRepo;
            _korisnikRepo = korisnikRepo;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var konzultacije = await _repo.GetAllAsync();
            return Ok(konzultacije);
        }

        [HttpGet("sve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetSve()
        {
            var konzultacije = await _repo.GetAllAsync();
            return Ok(konzultacije);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var konzultacija = await _repo.GetByIdAsync(id);
            if (konzultacija == null) return NotFound();
            return Ok(konzultacija);
        }

        [Authorize(Roles = "Mentor")]
        [HttpGet("mentor")]
        public async Task<IActionResult> GetForMentor()
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrWhiteSpace(email)) return Forbid();

            var mentor = (await _mentorRepo.GetAllAsync()).FirstOrDefault(m => m.Email == email);
            if (mentor == null) return Forbid();

            var list = await _repo.GetForMentorAsync(mentor.Id);
            return Ok(list);
        }

        [Authorize(Roles = "Korisnik")]
        [HttpGet("korisnik")]
        public async Task<IActionResult> GetForKorisnik()
        {
            var idClaim = User.Claims.FirstOrDefault(c => c.Type == "id");
            if (idClaim == null) return Unauthorized();

            if (!int.TryParse(idClaim.Value, out var korisnikId))
                return BadRequest("Neispravan ID korisnika.");

            var list = await _repo.GetForKorisnikAsync(korisnikId);
            return Ok(list);
        }

        [Authorize(Roles = "Korisnik")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateKonzultacijaDto dto)
        {
            var korisnikIdClaim = User.Claims.FirstOrDefault(c => c.Type == "id");
            if (korisnikIdClaim == null) return Unauthorized("Nedostaje ID korisnika u tokenu.");
            if (!int.TryParse(korisnikIdClaim.Value, out int korisnikId))
                return BadRequest("Neispravan ID korisnika.");

            var trajanje = dto.TrajanjeMin is 30 or 60 or 90 ? dto.TrajanjeMin : 90;

            // zabrani dupli termin istog mentora u isto vrijeme
            var taken = await _repo.IsMentorSlotTakenAsync(dto.MentorId, dto.DatumVrijeme);
            if (taken)
                return Conflict("Termin je zauzet za odabranog mentora u to vrijeme.");

            var konzultacija = new Konzultacija
            {
                MentorId = dto.MentorId,
                KorisnikId = korisnikId,
                DatumVrijeme = dto.DatumVrijeme,
                Opis = dto.Opis,
                Napomena = dto.Napomena,
                TrajanjeMin = trajanje,
                Status = Status.Zahtjevano,
                UrlSesije = GenerateTeamsUrl()
            };

            await _repo.AddAsync(konzultacija);

            // mail korisniku i mentoru (ovo je OK i treba ostati u API-u)
            var mentor = await _mentorRepo.GetByIdAsync(konzultacija.MentorId);
            var korisnik = await _korisnikRepo.GetByIdAsync(konzultacija.KorisnikId);

            if (mentor != null && korisnik != null)
            {
                if (!string.IsNullOrWhiteSpace(korisnik.Email))
                {
                    await _emailService.SendInviteEmailToUser(
                        korisnik.Email,
                        $"{mentor.Ime} {mentor.Prezime}",
                        konzultacija.UrlSesije!,
                        konzultacija.DatumVrijeme,
                        konzultacija.TrajanjeMin
                    );
                }

                if (!string.IsNullOrWhiteSpace(mentor.Email))
                {
                    await _emailService.SendInviteEmailToMentor(
                        mentor.Email,
                        $"{korisnik.Ime} {korisnik.Prezime}",
                        konzultacija.UrlSesije!,
                        konzultacija.DatumVrijeme,
                        konzultacija.TrajanjeMin
                    );
                }
            }

            return CreatedAtAction(nameof(Get), new { id = konzultacija.Id }, konzultacija);
        }

        // === NOVO: ocjena nakon završetka termina ===
        [Authorize(Roles = "Korisnik")]
        [HttpPost("{id}/ocjena")]
        public async Task<IActionResult> AddOcjena(int id, [FromBody] CreateOcjenaDto dto)
        {
            var idClaim = User.Claims.FirstOrDefault(c => c.Type == "id");
            if (idClaim == null) return Unauthorized();

            if (!int.TryParse(idClaim.Value, out var korisnikId))
                return BadRequest("Neispravan ID korisnika.");

            if (dto.Ocjena < 1 || dto.Ocjena > 5)
                return BadRequest("Ocjena mora biti 1-5.");

            var konz = await _repo.GetByIdAsync(id);
            if (konz == null) return NotFound();

            if (konz.KorisnikId != korisnikId)
                return Forbid();

            var trajanje = konz.TrajanjeMin <= 0 ? 90 : konz.TrajanjeMin;
            var kraj = konz.DatumVrijeme.AddMinutes(trajanje);

            if (DateTime.Now < kraj)
                return Conflict("Ocjenjivanje je moguće tek nakon završetka konzultacije.");

            if (konz.Ocjena != null)
                return Conflict("Ocjena je već poslana za ovu konzultaciju.");

            konz.Ocjena = new OcjenaKonzultacije
            {
                Ocjena = dto.Ocjena,
                Komentar = string.IsNullOrWhiteSpace(dto.Komentar) ? null : dto.Komentar.Trim()
            };

            await _repo.UpdateAsync(konz);
            return Ok();
        }

        [Authorize(Roles = "Mentor,Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            var konzultacija = await _repo.GetByIdAsync(id);
            if (konzultacija == null) return NotFound();

            if (!Enum.TryParse<Status>(dto.Status, out var parsedStatus))
                return BadRequest("Neispravan status.");

            if (User.IsInRole("Mentor"))
            {
                var email = User.FindFirstValue(ClaimTypes.Name);
                if (string.IsNullOrWhiteSpace(email)) return Forbid();

                var mentor = (await _mentorRepo.GetAllAsync()).FirstOrDefault(m => m.Email == email);
                if (mentor == null || konzultacija.MentorId != mentor.Id) return Forbid();
            }

            await _repo.UpdateStatusAsync(id, parsedStatus);

            var refreshed = await _repo.GetByIdAsync(id);
            if (refreshed?.Korisnik?.Email != null)
            {
                await _emailService.SendStatusEmailToUser(
                    refreshed.Korisnik.Email,
                    refreshed.Mentor != null ? $"{refreshed.Mentor.Ime} {refreshed.Mentor.Prezime}" : "Mentor",
                    refreshed.DatumVrijeme,
                    refreshed.TrajanjeMin <= 0 ? 90 : refreshed.TrajanjeMin,
                    parsedStatus.ToString(),
                    refreshed.UrlSesije
                );
            }

            return NoContent();
        }

        private static string GenerateTeamsUrl()
        {
            var a = Guid.NewGuid().ToString("N");
            var b = Guid.NewGuid().ToString("N");
            return $"https://teams.microsoft.com/l/meetup-join/{a}/{b}";
        }
    }
}
