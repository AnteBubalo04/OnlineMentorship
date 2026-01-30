using WebApp.Data;
using WebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class PodrucjaController : Controller
    {
        private readonly AppDbContext _ctx;
        public PodrucjaController(AppDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
    => View(await _ctx.Podrucja
        .Include(p => p.VrstaDjelatnosti)
        .OrderBy(p => p.Naziv)
        .ToListAsync());


        public async Task<IActionResult> Create()
        {
            ViewBag.VrsteDjelatnosti = await _ctx.VrsteDjelatnosti.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Podrucje model)
        {
            Console.WriteLine("POST metoda pozvana");

            if (await _ctx.Podrucja.AnyAsync(x => x.Naziv == model.Naziv))
                ModelState.AddModelError(nameof(model.Naziv), "Naziv mora biti jedinstven.");


            if (!ModelState.IsValid)
            {
                foreach (var kvp in ModelState)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        Console.WriteLine($"Greška u polju {kvp.Key}: {error.ErrorMessage}");
                    }
                }

                ViewBag.VrsteDjelatnosti = await _ctx.VrsteDjelatnosti.ToListAsync();
                return View(model);
            }


            _ctx.Podrucja.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int id)
        {
            var e = await _ctx.Podrucja.FindAsync(id);
            return e == null ? NotFound() : View(e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Podrucje model)
        {
            if (id != model.Id) return BadRequest();
            if (await _ctx.Podrucja.AnyAsync(x => x.Naziv == model.Naziv && x.Id != model.Id))
                ModelState.AddModelError(nameof(model.Naziv), "Naziv mora biti jedinstven.");
            if (!ModelState.IsValid) return View(model);

            _ctx.Entry(model).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var e = await _ctx.Podrucja.FindAsync(id);
            return e == null ? NotFound() : View(e);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var e = await _ctx.Podrucja.FindAsync(id);
            if (e == null) return NotFound();
            try
            {
                _ctx.Podrucja.Remove(e);
                await _ctx.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Nije moguće brisanje zbog povezanih zapisa.");
                return View(e);
            }
        }
    }
}
