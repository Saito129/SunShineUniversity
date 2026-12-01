using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IApplicationDbContext _context;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        private async Task<ApplicationUser?> FindUserByIdentifierAsync(string identifier)
        {
            string trimmed = identifier.Trim();
            var user = await _userManager.FindByEmailAsync(trimmed)
                ?? await _userManager.FindByNameAsync(trimmed);

            if (user != null)
            {
                return user;
            }

            // Support login using unique Student Roll Number (e.g., SSU-2026-001)
            string normalizedRoll = trimmed.ToUpperInvariant();
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentNumber.ToUpper() == normalizedRoll);

            if (student == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(student.UserId))
            {
                user = await _userManager.FindByIdAsync(student.UserId);
                if (user != null) return user;
            }

            if (!string.IsNullOrWhiteSpace(student.Email))
            {
                return await _userManager.FindByEmailAsync(student.Email);
            }

            return null;
        }

        private async Task LoadStudentLoginWindowContextAsync(string? studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return;
            }

            string normalized = studentId.Trim().ToUpperInvariant();
            var student = await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s =>
                    s.StudentNumber.ToUpper() == normalized ||
                    s.Email.ToUpper() == normalized);

            ViewBag.TargetStudent = student;
            ViewBag.StudentIdRoute = student?.StudentNumber ?? studentId.Trim();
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
            ViewBag.ReturnUrl = returnUrl;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Please enter both your Email / Student ID and Password.");
                return View();
            }

            var user = await FindUserByIdentifierAsync(email);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email / Student ID or password.");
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
        /// Dedicated Student Login Window — supports personalized URLs (/Account/StudentLogin/SSU-2026-001)
        /// as well as general student login using Student ID or University Email.
        /// </summary>
        [HttpGet("/Account/StudentLogin/{studentId?}")]
        public async Task<IActionResult> StudentLogin(string? studentId = null, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            await LoadStudentLoginWindowContextAsync(studentId);
            return View();
        }

        [HttpPost("/Account/StudentLogin/{studentId?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StudentLogin(string loginIdentifier, string password, bool rememberMe = false, string? studentId = null, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            await LoadStudentLoginWindowContextAsync(studentId ?? loginIdentifier);

            if (string.IsNullOrWhiteSpace(loginIdentifier) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Please enter your Student ID (or Email) and Password.");
                return View();
            }

            var user = await FindUserByIdentifierAsync(loginIdentifier);
            if (user == null)
            {
                ModelState.AddModelError("", "No student account found for that Student ID or Email.");
                return View();
            }

            if (!await _userManager.IsInRoleAsync(user, "Student"))
            {
                ModelState.AddModelError("", "This login window is reserved for enrolled students. Staff and faculty should use the main Portal Login.");
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard", new { area = "Student" });
            }

            ModelState.AddModelError("", "Incorrect password. Please verify your unique student credentials.");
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
