using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Web.Areas.Faculty.Controllers
{
    [Area("Faculty")]
    [Authorize(Roles = "Faculty,SystemAdministrator")]
    public class DashboardController : Controller
    {
        private readonly IFacultyService _facultyService;
        private readonly IReportService _reportService;
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            IFacultyService facultyService,
            IReportService reportService,
            IApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _facultyService = facultyService;
            _reportService = reportService;
            _context = context;
            _userManager = userManager;
        }

        private async Task<Domain.Entities.Faculty?> GetCurrentFacultyAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            if (user.PersonId.HasValue)
            {
                var f = await _facultyService.GetFacultyByIdAsync(user.PersonId.Value);
                if (f != null) return f;
            }

            return await _context.Faculties.Include(f => f.Department).FirstOrDefaultAsync(f => f.Email == user.Email)
                ?? await _context.Faculties.Include(f => f.Department).FirstOrDefaultAsync();
        }

        public async Task<IActionResult> Index()
        {
            var faculty = await GetCurrentFacultyAsync();
            if (faculty == null) return RedirectToAction("Login", "Account", new { area = "" });

            var semester = await _context.Semesters.FirstOrDefaultAsync(s => s.IsCurrent) 
                ?? await _context.Semesters.FirstAsync();

            var metrics = await _reportService.GetFacultyMetricsAsync(faculty.Id, semester.Id);
            return View(metrics);
        }

        public async Task<IActionResult> Courses()
        {
            var faculty = await GetCurrentFacultyAsync();
            if (faculty == null) return NotFound();

            var offerings = await _facultyService.GetFacultyAssignedOfferingsAsync(faculty.Id);
            return View(offerings);
        }

        public async Task<IActionResult> Roster(int offeringId)
        {
            var roster = await _facultyService.GetCourseOfferingRosterAsync(offeringId);
            var offering = await _context.CourseOfferings
                .Include(co => co.Course)
                .Include(co => co.Semester)
                .FirstOrDefaultAsync(co => co.Id == offeringId);

            ViewBag.Offering = offering;
            return View(roster);
        }

        public async Task<IActionResult> Attendance(int offeringId, DateTime? date = null)
        {
            var offering = await _context.CourseOfferings
                .Include(co => co.Course)
                .FirstOrDefaultAsync(co => co.Id == offeringId);

            var roster = await _facultyService.GetCourseOfferingRosterAsync(offeringId);
            var attendanceDate = date ?? DateTime.UtcNow.Date;
            var history = await _facultyService.GetAttendanceHistoryAsync(offeringId, attendanceDate);

            ViewBag.Offering = offering;
            ViewBag.Date = attendanceDate;
            ViewBag.History = history;
            return View(roster);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAttendance(int offeringId, DateTime date, List<int> presentStudentIds)
        {
            var roster = await _facultyService.GetCourseOfferingRosterAsync(offeringId);
            var attendanceList = new List<(int StudentId, bool IsPresent, string Remarks)>();

            foreach (var student in roster)
            {
                bool isPresent = presentStudentIds != null && presentStudentIds.Contains(student.Id);
                attendanceList.Add((student.Id, isPresent, isPresent ? "Present" : "Absent"));
            }

            await _facultyService.RecordAttendanceAsync(offeringId, date, attendanceList);
            TempData["SuccessMessage"] = $"Attendance successfully recorded for {date:dd MMM yyyy}!";
            return RedirectToAction(nameof(Attendance), new { offeringId, date });
        }

        public async Task<IActionResult> Timetable()
        {
            var faculty = await GetCurrentFacultyAsync();
            if (faculty == null) return NotFound();

            var offerings = await _facultyService.GetFacultyAssignedOfferingsAsync(faculty.Id);
            return View(offerings);
        }
    }
}
