using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers
{
    [Authorize(Policy = "UserOnly")]
    public class MyKonzultacijeController : Controller
    {
        private readonly ApiClient _api;

        public MyKonzultacijeController(ApiClient api)
        {
            _api = api;
        }

        public class KonzultacijaDto
        {
            public int Id { get; set; }
            public int MentorId { get; set; }
            public DateTime DatumVrijeme { get; set; }
            public int TrajanjeMin { get; set; }
            public string Status { get; set; } = "";
            public string? Opis { get; set; }
            public string? UrlSesije { get; set; }
            public MentorDto? Mentor { get; set; }
            public OcjenaDto? Ocjena { get; set; }
        }

        public class MentorDto
        {
            public int Id { get; set; }
            public string Ime { get; set; } = "";
            public string Prezime { get; set; } = "";
            public string? Email { get; set; }
        }

        public class OcjenaDto
        {
            public int Id { get; set; }
            public int Ocjena { get; set; }
            public string? Komentar { get; set; }
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var list = await _api.GetAsync<List<KonzultacijaDto>>("/api/konzultacija/korisnik", token) ?? new();
            return View(list);
        }
    }
}
