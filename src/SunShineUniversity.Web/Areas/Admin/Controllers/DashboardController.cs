using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SystemAdministrator,Registrar,FinanceOfficer")]
    public class DashboardController : Controller
    {
        private readonly IReportService _reportService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly ICourseService _courseService;
        private readonly IAdmissionService _admissionService;
        private readonly IFinanceService _financeService;
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            IReportService reportService,
            IStudentService studentService,
            IFacultyService facultyService,
            ICourseService courseService,
            IAdmissionService admissionService,
            IFinanceService financeService,
            IApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _reportService = reportService;
            _studentService = studentService;
            _facultyService = facultyService;
            _courseService = courseService;
            _admissionService = admissionService;
            _financeService = financeService;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var metrics = await _reportService.GetAdminMetricsAsync();
            return View(metrics);
        }

        public async Task<IActionResult> Students(string? search = null, int? programmeId = null, int? departmentId = null)
        {
            var students = await _studentService.GetAllStudentsAsync(programmeId, departmentId, search);
            ViewBag.Programmes = await _context.Programmes.ToListAsync();
            ViewBag.Departments = await _context.Departments.ToListAsync();
            ViewBag.Search = search;
            return View(students);
        }

        public async Task<IActionResult> StudentDetails(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null) return NotFound();

            var records = await _studentService.GetAcademicRecordsAsync(id);
            var holds = await _studentService.GetStudentHoldsAsync(id);
            var invoices = await _financeService.GetStudentInvoicesAsync(id);

            ViewBag.Records = records;
            ViewBag.Holds = holds;
            ViewBag.Invoices = invoices;
            return View(student);
        }

        public async Task<IActionResult> Faculty()
        {
            var facultyList = await _facultyService.GetAllFacultyAsync();
            return View(facultyList);
        }

        public async Task<IActionResult> Courses()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(courses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course model)
        {
            if (ModelState.IsValid)
            {
                await _courseService.CreateCourseAsync(model);
                TempData["SuccessMessage"] = $"Course '{model.Code} - {model.Title}' added to catalog.";
            }
            return RedirectToAction(nameof(Courses));
        }

        public async Task<IActionResult> CourseOfferings()
        {
            var semester = await _context.Semesters.FirstOrDefaultAsync(s => s.IsCurrent) 
                ?? await _context.Semesters.FirstAsync();

            var offerings = await _courseService.GetActiveOfferingsAsync(semester.Id);
            ViewBag.Semester = semester;
            return View(offerings);
        }

        public async Task<IActionResult> Admissions(ApplicationStatus? status = null)
        {
            var apps = await _admissionService.GetAllApplicationsAsync(status);
            ViewBag.SelectedStatus = status;
            return View(apps);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptApplicant(int id)
        {
            try
            {
                var student = await _admissionService.ConvertApplicantToStudentAsync(id);
                TempData["SuccessMessage"] = $"Applicant successfully accepted! New student record created with Student ID: {student.StudentNumber}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Admissions));
        }

        public async Task<IActionResult> Finance()
        {
            var invoices = await _financeService.GetAllInvoicesAsync();
            var feeStructures = await _financeService.GetFeeStructuresAsync();
            var activeHolds = await _context.RegistrationHolds
                .Include(h => h.Student)
                .Where(h => !h.IsResolved)
                .ToListAsync();

            ViewBag.FeeStructures = feeStructures;
            ViewBag.ActiveHolds = activeHolds;
            return View(invoices);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceHold(int studentId, string reason, HoldType holdType)
        {
            var user = await _userManager.GetUserAsync(User);
            var placedBy = user?.FullName ?? "Administrator";

            var hold = new RegistrationHold
            {
                StudentId = studentId,
                Reason = reason,
                HoldType = holdType,
                PlacedBy = placedBy,
                IsResolved = false
            };

            _context.RegistrationHolds.Add(hold);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Hold ({holdType}) placed on student record.";
            return RedirectToAction(nameof(Finance));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReleaseHold(int holdId)
        {
            var user = await _userManager.GetUserAsync(User);
            var resolvedBy = user?.FullName ?? "Administrator";

            await _financeService.ReleaseHoldAsync(holdId, resolvedBy);
            TempData["SuccessMessage"] = "Hold has been released successfully.";
            return RedirectToAction(nameof(Finance));
        }

        public async Task<IActionResult> Reports()
        {
            var metrics = await _reportService.GetAdminMetricsAsync();
            var departments = await _context.Departments
                .Include(d => d.Students)
                .Include(d => d.Courses)
                .Include(d => d.FacultyMembers)
                .ToListAsync();

            ViewBag.Departments = departments;
            return View(metrics);
        }

        public async Task<IActionResult> AuditLogs()
        {
            var logs = await _context.AuditLogs.OrderByDescending(l => l.CreatedAt).Take(50).ToListAsync();
            return View(logs);
        }
    }
}
