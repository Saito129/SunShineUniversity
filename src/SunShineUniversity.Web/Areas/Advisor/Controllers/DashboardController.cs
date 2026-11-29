using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Web.Areas.Advisor.Controllers
{
    [Area("Advisor")]
    [Authorize(Roles = "AcademicAdvisor,SystemAdministrator")]
    public class DashboardController : Controller
    {
        private readonly IAcademicAdvisorService _advisorService;
        private readonly IReportService _reportService;
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            IAcademicAdvisorService advisorService,
            IReportService reportService,
            IApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _advisorService = advisorService;
            _reportService = reportService;
            _context = context;
            _userManager = userManager;
        }

        private async Task<AcademicAdvisor?> GetCurrentAdvisorAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            if (user.PersonId.HasValue)
            {
                var adv = await _advisorService.GetAdvisorByIdAsync(user.PersonId.Value);
                if (adv != null) return adv;
            }

            return await _context.AcademicAdvisors.Include(a => a.Department).FirstOrDefaultAsync(a => a.Email == user.Email)
                ?? await _context.AcademicAdvisors.Include(a => a.Department).FirstOrDefaultAsync();
        }

        public async Task<IActionResult> Index()
        {
            var advisor = await GetCurrentAdvisorAsync();
            if (advisor == null) return RedirectToAction("Login", "Account", new { area = "" });

            var metrics = await _reportService.GetAdvisorMetricsAsync(advisor.Id);
            return View(metrics);
        }

        public async Task<IActionResult> AssignedStudents()
        {
            var advisor = await GetCurrentAdvisorAsync();
            if (advisor == null) return NotFound();

            var students = await _advisorService.GetAssignedStudentsAsync(advisor.Id);
            ViewBag.Advisor = advisor;
            return View(students);
        }

        public async Task<IActionResult> ReviewRegistration(int id)
        {
            var reg = await _advisorService.GetRegistrationForReviewAsync(id);
            if (reg == null) return NotFound();

            var advisor = await GetCurrentAdvisorAsync();
            ViewBag.Advisor = advisor;
            return View(reg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitDecision(int registrationId, ApprovalStatus decision, string comments)
        {
            var advisor = await GetCurrentAdvisorAsync();
            if (advisor == null) return Unauthorized();

            await _advisorService.ReviewRegistrationAsync(registrationId, advisor.Id, decision, comments);
            TempData["SuccessMessage"] = $"Registration decision recorded: {decision}. Student has been notified.";
            return RedirectToAction(nameof(Index));
        }
    }
}
