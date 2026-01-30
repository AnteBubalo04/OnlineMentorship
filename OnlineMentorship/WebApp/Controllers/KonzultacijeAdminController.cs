using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class KonzultacijeAdminController : Controller
    {
        private readonly ApiClient _api;

        public KonzultacijeAdminController(ApiClient api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var list = await _api.GetAsync<List<object>>("/api/konzultacija/sve", token) ?? new();
            return View(list);
        }
    }
}
