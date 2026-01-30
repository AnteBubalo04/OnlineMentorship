using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class VrsteDjelatnostiController : Controller
    {
        private readonly AppDbContext _ctx;
        public VrsteDjelatnostiController(AppDbContext ctx) => _ctx = ctx;

        // LIST
        public async Task<IActionResult> Index()
        {
            var list = await _ctx.VrsteDjelatnosti
                .Include(v => v.Podrucja)
                .OrderBy(v => v.Naziv)
                .ToListAsync();
            return View(list);
        }

        // CREATE
        public IActionResult Create()
        {
            var model = new VrstaDjelatnosti
            {
                Podrucja = new List<Podrucje> { new Podrucje() }
            };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VrstaDjelatnosti model, string[] naziviPodrucja, string[] opisiPodrucja)
        {
            if (string.IsNullOrWhiteSpace(model.Naziv))
                ModelState.AddModelError(nameof(model.Naziv), "Naziv je obavezan.");

            var podrucjaList = new List<Podrucje>();
            if (naziviPodrucja != null)
            {
                for (int i = 0; i < naziviPodrucja.Length; i++)
                {
                    var n = naziviPodrucja[i]?.Trim() ?? string.Empty;
                    var o = (opisiPodrucja != null && i < opisiPodrucja.Length) ? (opisiPodrucja[i]?.Trim() ?? string.Empty) : string.Empty;

                    if (string.IsNullOrWhiteSpace(n) || string.IsNullOrWhiteSpace(o))
                        continue;

                    podrucjaList.Add(new Podrucje { Naziv = n, Opis = o });
                }
            }

            if (podrucjaList.Count == 0)
                ModelState.AddModelError("", "Morate unijeti barem jedno područje sa nazivom i opisom.");

            if (!ModelState.IsValid)
            {
                model.Podrucja = podrucjaList.Count > 0 ? podrucjaList : new List<Podrucje> { new Podrucje() };
                return View(model);
            }

            model.Podrucja = podrucjaList;
            _ctx.VrsteDjelatnosti.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var vrsta = await _ctx.VrsteDjelatnosti
                .Include(v => v.Podrucja)
                .FirstOrDefaultAsync(v => v.Id == id);

            return vrsta == null ? NotFound() : View(vrsta);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VrstaDjelatnosti model)
        {
            if (id != model.Id) return BadRequest();

            if (await _ctx.VrsteDjelatnosti.AnyAsync(x => x.Naziv == model.Naziv && x.Id != model.Id))
                ModelState.AddModelError(nameof(model.Naziv), "Naziv mora biti jedinstven.");

            if (!ModelState.IsValid)
            {
                model.Podrucja = await _ctx.Podrucja
                    .Where(p => p.VrstaDjelatnostiId == model.Id)
                    .ToListAsync();
                return View(model);
            }

            var vrsta = await _ctx.VrsteDjelatnosti
                .Include(v => v.Podrucja)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vrsta == null) return NotFound();

            vrsta.Naziv = model.Naziv;

            // update područja
            if (model.Podrucja != null && model.Podrucja.Any())
            {
                foreach (var p in model.Podrucja)
                {
                    var existing = vrsta.Podrucja.FirstOrDefault(x => x.Id == p.Id);
                    if (existing != null)
                    {
                        existing.Naziv = p.Naziv;
                        existing.Opis = p.Opis;
                    }
                }
            }

            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var vrsta = await _ctx.VrsteDjelatnosti
                .Include(v => v.Podrucja)
                .FirstOrDefaultAsync(v => v.Id == id);

            return vrsta == null ? NotFound() : View(vrsta);
        }

        // DELETE (POST) – briše vrstu i sva područja
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vrsta = await _ctx.VrsteDjelatnosti
                .Include(v => v.Podrucja)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vrsta == null) return NotFound();

            _ctx.Podrucja.RemoveRange(vrsta.Podrucja);
            _ctx.VrsteDjelatnosti.Remove(vrsta);
            await _ctx.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
