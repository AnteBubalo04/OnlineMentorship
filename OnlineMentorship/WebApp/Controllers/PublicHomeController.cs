using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models.ViewModels;

namespace WebApp.Controllers
{
    [AllowAnonymous]
    public class PublicHomeController : Controller
    {
        private readonly AppDbContext _ctx;
        public PublicHomeController(AppDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var vrste = await _ctx.VrsteDjelatnosti
                .Include(v => v.Podrucja)
                .OrderBy(v => v.Naziv)
                .ToListAsync();

            var podrucja = await _ctx.Podrucja
                .Include(p => p.VrstaDjelatnosti)
                .Include(p => p.MentorPodrucja).ThenInclude(mp => mp.Mentor)
                .OrderBy(p => p.VrstaDjelatnosti!.Naziv)
                .ThenBy(p => p.Naziv)
                .ToListAsync();

            // Mentore dohvatimo s područjima (za prikaz liste područja uz mentora)
            var mentori = await _ctx.Mentori
                .Include(m => m.VrstaDjelatnosti)
                .Include(m => m.MentorPodrucja).ThenInclude(mp => mp.Podrucje)
                    .ThenInclude(p => p!.VrstaDjelatnosti)
                .OrderBy(m => m.Prezime).ThenBy(m => m.Ime)
                .ToListAsync();

            var vm = new PublicHomeVM
            {
                Vrste = vrste,
                Podrucja = podrucja,
                Mentori = mentori
            };

            return View(vm);
        }
    }
}
