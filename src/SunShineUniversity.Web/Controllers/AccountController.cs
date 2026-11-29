using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Please enter both Email and Password.");
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToRoleDashboard(user.UserRole);
            }

            ModelState.AddModelError("", "Invalid login attempt. Please check your credentials.");
            return View();
        }

        /// <summary>
        /// Quick demonstration 1-click login helper for examiner and viva demonstration.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickLogin(string demoEmail)
        {
            var user = await _userManager.FindByEmailAsync(demoEmail);
            if (user != null)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToRoleDashboard(user.UserRole);
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectToRoleDashboard(string role)
        {
            return role switch
            {
                "Student" => RedirectToAction("Index", "Dashboard", new { area = "Student" }),
                "Faculty" => RedirectToAction("Index", "Dashboard", new { area = "Faculty" }),
                "AcademicAdvisor" => RedirectToAction("Index", "Dashboard", new { area = "Advisor" }),
                "SystemAdministrator" or "Registrar" or "FinanceOfficer" => RedirectToAction("Index", "Dashboard", new { area = "Admin" }),
                _ => RedirectToAction("Index", "Home")
            };
        }
    }
}
