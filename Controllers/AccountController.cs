using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatch.Business;
using SkillMatch.Domain;

namespace SkillMatch.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService _accounts;

        public AccountController(AccountService accounts)
        {
            _accounts = accounts;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string name, string email, string password, string confirmPassword)
        {
            var result = _accounts.Register(name, email, password, confirmPassword);
            if (!result.Ok)
            {
                ViewBag.Error = result.Message;
                ViewBag.Name = name;
                ViewBag.Email = email;
                return View();
            }

            var user = _accounts.GetProfile(result.Id);
            await SignInUser(user);
            return RedirectToAction("Index", "Cv");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = _accounts.Authenticate(email, password);
            if (user == null)
            {
                ViewBag.Error = "Email or password is not correct.";
                ViewBag.Email = email;
                return View();
            }

            await SignInUser(user);
            if (user.Role == UserRole.Admin)
            {
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Index", "Cv");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "Student")]
        [HttpGet]
        public IActionResult Profile()
        {
            var user = _accounts.GetProfile(CurrentUserId());
            return View(user);
        }

        [Authorize(Roles = "Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(string name)
        {
            var result = _accounts.UpdateProfile(CurrentUserId(), name);
            ViewBag.Message = result.Message;
            ViewBag.Ok = result.Ok;
            return View(_accounts.GetProfile(CurrentUserId()));
        }

        public IActionResult Denied()
        {
            return View();
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        private async Task SignInUser(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }
    }
}
