using WebApp.Data;
using WebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class MentorPodrucjaController : Controller
    {
        private readonly AppDbContext _ctx;
        public MentorPodrucjaController(AppDbContext ctx) => _ctx = ctx;

        // LIST
        public async Task<IActionResult> Index()
        {
            var list = await _ctx.MentorPodrucja
                .Include(mp => mp.Mentor)
                .Include(mp => mp.Podrucje)
                .OrderBy(mp => mp.Mentor!.Ime).ThenBy(mp => mp.Mentor!.Prezime)
                .ThenBy(mp => mp.Podrucje!.Naziv)
                .ToListAsync();

            return View(list);
        }

        // CREATE (GET)
        public async Task<IActionResult> Create()
        {
            var mentori = await _ctx.Mentori
                .OrderBy(m => m.Ime).ThenBy(m => m.Prezime)
                .Select(m => new { m.Id, PunoIme = m.Ime + " " + m.Prezime })
                .ToListAsync();

            ViewBag.Mentori = mentori;
            ViewBag.Podrucja = await _ctx.Podrucja.OrderBy(p => p.Naziv).ToListAsync();
            return View(new MentorPodrucje());
        }

        // CREATE (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MentorPodrucje model)
        {
            // provjere
            if (!await _ctx.Mentori.AnyAsync(m => m.Id == model.MentorId))
                ModelState.AddModelError(nameof(model.MentorId), "Mentor ne postoji.");

            if (!await _ctx.Podrucja.AnyAsync(p => p.Id == model.PodrucjeId))
                ModelState.AddModelError(nameof(model.PodrucjeId), "Područje ne postoji.");

            var exists = await _ctx.MentorPodrucja
                .AnyAsync(x => x.MentorId == model.MentorId && x.PodrucjeId == model.PodrucjeId);

            if (exists)
                ModelState.AddModelError(string.Empty, "Veza već postoji.");

            if (!ModelState.IsValid)
            {
                var mentori = await _ctx.Mentori
                    .OrderBy(m => m.Ime).ThenBy(m => m.Prezime)
                    .Select(m => new { m.Id, PunoIme = m.Ime + " " + m.Prezime })
                    .ToListAsync();
                ViewBag.Mentori = mentori;
                ViewBag.Podrucja = await _ctx.Podrucja.OrderBy(p => p.Naziv).ToListAsync();
                return View(model);
            }

            _ctx.MentorPodrucja.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE (GET) - prima composite key iz query stringa kao u tvom linku
        public async Task<IActionResult> Delete(int mentorId, int podrucjeId)
        {
            var e = await _ctx.MentorPodrucja
                .Include(mp => mp.Mentor)
                .Include(mp => mp.Podrucje)
                .FirstOrDefaultAsync(x => x.MentorId == mentorId && x.PodrucjeId == podrucjeId);

            if (e == null) return NotFound();
            return View(e);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int mentorId, int podrucjeId)
        {
            var e = await _ctx.MentorPodrucja.FindAsync(mentorId, podrucjeId);
            if (e == null) return NotFound();

            _ctx.MentorPodrucja.Remove(e);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
