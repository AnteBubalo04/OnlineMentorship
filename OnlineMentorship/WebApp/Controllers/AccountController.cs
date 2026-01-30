using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Services;

namespace WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiClient _api;

        public AccountController(ApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        public class LoginDto
        {
            public string Email { get; set; } = "";
            public string Lozinka { get; set; } = "";
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            var (ok, err, data) = await _api.PostAsync<LoginDto, TokenResponse>("/api/auth/login", dto);
            if (!ok || data?.Token == null)
            {
                ViewBag.Error = err ?? "Neispravni podaci.";
                return View();
            }

            await SignInFromTokenAsync(data.Token);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Redirect po ulozi
            var role = User.FindFirstValue(ClaimTypes.Role);
            return role switch
            {
                "Admin" => RedirectToAction("Index", "Home"),
                "Mentor" => RedirectToAction("Index", "MentorKonzultacije"),
                _ => RedirectToAction("Index", "MyKonzultacije")
            };
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        public class RegisterDto
        {
            public string Ime { get; set; } = "";
            public string Prezime { get; set; } = "";
            public string Email { get; set; } = "";
            public string Lozinka { get; set; } = "";
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            // 1) Register
            var (ok1, err1, _) = await _api.PostAsync<RegisterDto, string>("/api/auth/register", dto);
            if (!ok1)
            {
                ViewBag.Error = err1 ?? "Registracija nije uspjela.";
                return View();
            }

            // 2) Auto login
            var (ok2, err2, data2) = await _api.PostAsync<LoginDto, TokenResponse>("/api/auth/login",
                new LoginDto { Email = dto.Email, Lozinka = dto.Lozinka });

            if (!ok2 || data2?.Token == null)
            {
                ViewBag.Error = err2 ?? "Registracija je uspjela, ali prijava nije.";
                return View();
            }

            await SignInFromTokenAsync(data2.Token);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            var role = User.FindFirstValue(ClaimTypes.Role);
            return role switch
            {
                "Admin" => RedirectToAction("Index", "Home"),
                "Mentor" => RedirectToAction("Index", "MentorKonzultacije"),
                _ => RedirectToAction("Index", "MyKonzultacije")
            };
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("jwt");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "PublicHome");
        }

        public class TokenResponse
        {
            public string Token { get; set; } = "";
        }

        private async Task SignInFromTokenAsync(string jwt)
        {
            HttpContext.Session.SetString("jwt", jwt);

            var claims = JwtHelper.ExtractClaims(jwt).ToList();

            // osiguraj ClaimTypes.Role i ClaimTypes.Name jer cookie auth i policy to očekuju
            var role = JwtHelper.GetRole(jwt);
            var email = JwtHelper.GetEmail(jwt);

            if (role != null && !claims.Any(c => c.Type == ClaimTypes.Role))
                claims.Add(new Claim(ClaimTypes.Role, role));

            if (email != null && !claims.Any(c => c.Type == ClaimTypes.Name))
                claims.Add(new Claim(ClaimTypes.Name, email));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true }
            );
        }
    }
}
