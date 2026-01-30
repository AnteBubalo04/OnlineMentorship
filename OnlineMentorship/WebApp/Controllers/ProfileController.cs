using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class ProfileVM
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(100)] public string Ime { get; set; } = "";
        [Required, StringLength(100)] public string Prezime { get; set; } = "";
        [Phone] public string? Telefon { get; set; }
    }

    [Authorize(Policy = "AdminOnly")]
    public class ProfileController : Controller
    {
        // demo in-memory profil
        private static ProfileVM _profil = new ProfileVM
        {
            Email = "admin@example.com",
            Ime = "Admin",
            Prezime = "User",
            Telefon = "+385 91 000 0000"
        };

        public IActionResult Index() => View(_profil);

        [HttpPost]
        public IActionResult Update([FromBody] ProfileVM model)
        {
            if (!ModelState.IsValid)
            {
                var errs = ModelState.Where(kv => kv.Value?.Errors.Count > 0)
                    .ToDictionary(k => k.Key, v => v.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
                return Json(new { ok = false, errors = errs });
            }

            _profil = model;
            return Json(new { ok = true, message = "Profil ažuriran." });
        }
    }
}
