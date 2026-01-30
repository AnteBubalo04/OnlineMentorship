using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers
{
    [Authorize(Policy = "MentorOnly")]
    public class MentorKonzultacijeController : Controller
    {
        private readonly ApiClient _api;

        public MentorKonzultacijeController(ApiClient api)
        {
            _api = api;
        }

        public class KonzultacijaDto
        {
            public int Id { get; set; }
            public DateTime DatumVrijeme { get; set; }
            public int TrajanjeMin { get; set; }
            public string Status { get; set; } = "";
            public string? Opis { get; set; }
            public string? UrlSesije { get; set; }
            public KorisnikDto? Korisnik { get; set; }
        }

        public class KorisnikDto
        {
            public int Id { get; set; }
            public string Ime { get; set; } = "";
            public string Prezime { get; set; } = "";
            public string Email { get; set; } = "";
        }

        public class UpdateStatusDto
        {
            public string Status { get; set; } = "";
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var list = await _api.GetAsync<List<KonzultacijaDto>>("/api/konzultacija/mentor", token) ?? new();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(int id, string status)
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var (ok, err) = await _api.PutAsync($"/api/konzultacija/{id}/status", new UpdateStatusDto { Status = status }, token);
            if (!ok)
                TempData["MentorError"] = $"Greška: {err}";
            else
                TempData["MentorOk"] = "Status ažuriran.";

            return RedirectToAction(nameof(Index));
        }
    }
}
