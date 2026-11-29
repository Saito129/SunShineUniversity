using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Web.Controllers
{
    public class AdmissionsController : Controller
    {
        private readonly IAdmissionService _admissionService;
        private readonly IApplicationDbContext _context;

        public AdmissionsController(IAdmissionService admissionService, IApplicationDbContext context)
        {
            _admissionService = admissionService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Programmes = await _context.Programmes.Include(p => p.Department).Where(p => p.IsActive).ToListAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Apply(int? programmeId = null)
        {
            var programmes = await _context.Programmes.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();
            ViewBag.Programmes = new SelectList(programmes, "Id", "Name", programmeId);
            
            var model = new AdmissionApplication
            {
                ProgrammeId = programmeId ?? (programmes.Count > 0 ? programmes[0].Id : 0),
                DateOfBirth = DateTime.UtcNow.AddYears(-19)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(AdmissionApplication model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email) || model.ProgrammeId <= 0)
            {
                ModelState.AddModelError("", "Please fill in all mandatory fields.");
                var programmes = await _context.Programmes.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();
                ViewBag.Programmes = new SelectList(programmes, "Id", "Name", model.ProgrammeId);
                return View(model);
            }

            var created = await _admissionService.SubmitApplicationAsync(model);
            TempData["SuccessMessage"] = $"Your admission application has been successfully submitted! Your Application Number is: {created.ApplicationNumber}";
            return RedirectToAction(nameof(Confirmation), new { appNumber = created.ApplicationNumber });
        }

        public async Task<IActionResult> Confirmation(string appNumber)
        {
            var app = await _admissionService.GetApplicationByNumberAsync(appNumber);
            if (app == null) return NotFound();
            return View(app);
        }

        [HttpGet]
        public async Task<IActionResult> ApplicationStatus(string? appNumber = null)
        {
            if (string.IsNullOrWhiteSpace(appNumber))
            {
                return View();
            }

            var app = await _admissionService.GetApplicationByNumberAsync(appNumber);
            if (app == null)
            {
                ViewBag.ErrorMessage = $"No admission application found matching reference '{appNumber}'. Please check your number.";
            }

            return View(app);
        }
    }
}
