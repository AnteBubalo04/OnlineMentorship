using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly AppDbContext _ctx;

        public BookingController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public class BookingRequestVM
        {
            [Required]
            public int MentorId { get; set; }

            [Required]
            public DateTime Datum { get; set; }

            [Required]
            public TimeSpan Vrijeme { get; set; }

            [Required]
            [Range(30, 90)]
            public int TrajanjeMin { get; set; } = 90;

            public string? Opis { get; set; }
            public string? Napomena { get; set; }
        }

        // POST /Booking/Request
        // Napomena: ime metode nije "Request" (da ne skriva ControllerBase.Request),
        // ali ruta/akcija ostaje "Request".
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Request")]
        public async Task<IActionResult> RequestConsultation(BookingRequestVM vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["BookingError"] = "Molimo ispunite obavezna polja.";
                return Redirect("/PublicHome/Index#booking");
            }

            // mentor mora postojati
            var mentor = await _ctx.Mentori.FirstOrDefaultAsync(m => m.Id == vm.MentorId);
            if (mentor == null)
            {
                TempData["BookingError"] = "Mentor ne postoji.";
                return Redirect("/PublicHome/Index#booking");
            }

            // Ovdje ti kasnije ide logika spremanja u bazu + mail.
            // Trenutno ostavljam samo success poruku da se build ne ruši.
            TempData["BookingOk"] = "Zahtjev je zaprimljen (funkcionalnost obrade je u izradi).";
            return Redirect("/PublicHome/Index#booking");
        }
    }
}
