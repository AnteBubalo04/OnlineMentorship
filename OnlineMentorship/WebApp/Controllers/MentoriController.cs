using WebApp.Data;
using WebApp.Models;
using WebApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Services;

namespace WebApp.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class MentoriController : Controller
    {
        private readonly AppDbContext _ctx;
        private readonly EmailSender _emailSender;

        public MentoriController(AppDbContext ctx, EmailSender emailSender)
        {
            _ctx = ctx;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> Index(string? search, int? podrucjeId, int page = 1)
        {
            const int pageSize = 10;

            var q = _ctx.Mentori
                .Include(m => m.VrstaDjelatnosti)
                .Include(m => m.MentorPodrucja).ThenInclude(mp => mp.Podrucje)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(m =>
                    m.Ime.Contains(search) ||
                    m.Prezime.Contains(search) ||
                    (m.Opis != null && m.Opis.Contains(search)));

            if (podrucjeId.HasValue)
                q = q.Where(m => m.MentorPodrucja.Any(mp => mp.PodrucjeId == podrucjeId.Value));

            var total = await q.CountAsync();
            var items = await q
                .OrderBy(m => m.Ime).ThenBy(m => m.Prezime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new MentorListVM
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                Total = total,
                Search = search,
                PodrucjeId = podrucjeId,
                Podrucja = await _ctx.Podrucja.OrderBy(p => p.Naziv).ToListAsync()
            };
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Vrste = await _ctx.VrsteDjelatnosti.OrderBy(v => v.Naziv).ToListAsync();
            ViewBag.Podrucja = await _ctx.Podrucja.OrderBy(p => p.Naziv).ToListAsync();
            return View(new Mentor());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Mentor model, int[] odabranaPodrucja)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Vrste = await _ctx.VrsteDjelatnosti.OrderBy(v => v.Naziv).ToListAsync();
                ViewBag.Podrucja = await _ctx.Podrucja.OrderBy(p => p.Naziv).ToListAsync();
                return View(model);
            }

            _ctx.Mentori.Add(model);
            await _ctx.SaveChangesAsync();

            if (odabranaPodrucja != null && odabranaPodrucja.Length > 0)
            {
                foreach (var pid in odabranaPodrucja)
                {
                    _ctx.MentorPodrucja.Add(new MentorPodrucje
                    {
                        MentorId = model.Id,
                        PodrucjeId = pid
                    });
                }
                await _ctx.SaveChangesAsync();
            }

            // === NOVO: email poziv mentoru da se registrira ===
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                try
                {
                    await _emailSender.SendMentorInviteAsync(model.Email, $"{model.Ime} {model.Prezime}");
                }
                catch
                {
                    // namjerno: ne rušimo create mentora ako email padne
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _ctx.Mentori.FindAsync(id);
            if (entity == null) return NotFound();

            ViewBag.Vrste = await _ctx.VrsteDjelatnosti.OrderBy(v => v.Naziv).ToListAsync();
            return View(entity);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Mentor model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Vrste = await _ctx.VrsteDjelatnosti.OrderBy(v => v.Naziv).ToListAsync();
                return View(model);
            }

            _ctx.Entry(model).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _ctx.Mentori
                .Include(m => m.VrstaDjelatnosti)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _ctx.Mentori.FindAsync(id);
            if (entity == null) return NotFound();

            try
            {
                _ctx.Mentori.Remove(entity);
                await _ctx.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Nije moguće obrisati zapis zbog povezanih podataka.");
                return View(entity);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPodrucjaByVrsta(int vrstaId)
        {
            var podrucja = await _ctx.Podrucja
                .Where(p => p.VrstaDjelatnostiId == vrstaId)
                .Select(p => new { id = p.Id, naziv = p.Naziv })
                .ToListAsync();

            return Json(podrucja);
        }
    }
}
