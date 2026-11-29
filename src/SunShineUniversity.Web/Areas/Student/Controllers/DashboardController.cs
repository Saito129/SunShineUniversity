using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.DTOs;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.DataStructures;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Web.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student,SystemAdministrator")]
    public class DashboardController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IRegistrationService _registrationService;
        private readonly IFinanceService _financeService;
        private readonly INotificationService _notificationService;
        private readonly IReportService _reportService;
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            IStudentService studentService,
            ICourseService courseService,
            IRegistrationService registrationService,
            IFinanceService financeService,
            INotificationService notificationService,
            IReportService reportService,
            IApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _studentService = studentService;
            _courseService = courseService;
            _registrationService = registrationService;
            _financeService = financeService;
            _notificationService = notificationService;
            _reportService = reportService;
            _context = context;
            _userManager = userManager;
        }

        private async Task<Domain.Entities.Student?> GetCurrentStudentAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            if (user.PersonId.HasValue)
            {
                var s = await _studentService.GetStudentByIdAsync(user.PersonId.Value);
                if (s != null) return s;
            }

            // Fallback for Admin testing or by email
            return await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Include(s => s.AcademicAdvisor)
                .FirstOrDefaultAsync(s => s.Email == user.Email)
                ?? await _context.Students.Include(s => s.Programme).Include(s => s.Department).Include(s => s.AcademicAdvisor).FirstOrDefaultAsync();
        }

        private async Task<Semester> GetCurrentSemesterAsync()
        {
            return await _context.Semesters.FirstOrDefaultAsync(s => s.IsCurrent) 
                ?? await _context.Semesters.FirstAsync();
        }

        public async Task<IActionResult> Index()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return RedirectToAction("Login", "Account", new { area = "" });

            var semester = await GetCurrentSemesterAsync();
            var metrics = await _reportService.GetStudentMetricsAsync(student.Id, semester.Id);
            return View(metrics);
        }

        public async Task<IActionResult> Profile()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(string phoneNumber, string address, string guardianName, string guardianPhone)
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            await _studentService.UpdateProfileAsync(student.Id, phoneNumber, address, guardianName, guardianPhone);
            TempData["SuccessMessage"] = "Profile contact details successfully updated.";
            return RedirectToAction(nameof(Profile));
        }

        public async Task<IActionResult> Academics()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var records = await _studentService.GetAcademicRecordsAsync(student.Id);
            ViewBag.Student = student;
            return View(records);
        }

        public async Task<IActionResult> CourseCatalogue(string? search = null, int? departmentId = null, int? semester = null)
        {
            var courses = await _courseService.GetAllCoursesAsync(search, departmentId, semester);
            ViewBag.Departments = await _context.Departments.ToListAsync();
            ViewBag.Search = search;
            ViewBag.SelectedDept = departmentId;
            return View(courses);
        }

        public async Task<IActionResult> CourseRegistration()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var semester = await GetCurrentSemesterAsync();
            var activePeriod = await _context.RegistrationPeriods.FirstOrDefaultAsync(rp => rp.SemesterId == semester.Id && rp.IsActive);
            var offerings = await _courseService.GetActiveOfferingsAsync(semester.Id);
            var currentReg = await _registrationService.GetCurrentRegistrationAsync(student.Id, semester.Id);
            var activeHolds = await _studentService.GetStudentHoldsAsync(student.Id);

            ViewBag.Student = student;
            ViewBag.Semester = semester;
            ViewBag.ActivePeriod = activePeriod;
            ViewBag.CurrentRegistration = currentReg;
            ViewBag.ActiveHolds = activeHolds;
            ViewBag.SelectedOfferingIds = currentReg?.Items.Select(i => i.CourseOfferingId).ToList() ?? new List<int>();

            return View(offerings);
        }

        [HttpPost]
        public async Task<IActionResult> ValidateSelection([FromBody] List<int> courseOfferingIds)
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return Unauthorized();

            var semester = await GetCurrentSemesterAsync();
            var summary = await _registrationService.ValidateCourseSelectionAsync(student.Id, semester.Id, courseOfferingIds);
            return Json(summary);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRegistration([FromBody] List<int> courseOfferingIds)
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return Unauthorized();

            var semester = await GetCurrentSemesterAsync();
            try
            {
                var reg = await _registrationService.SubmitPreRegistrationAsync(student.Id, semester.Id, courseOfferingIds);
                return Json(new { success = true, referenceNumber = reg.ReferenceNumber, message = "Pre-registration plan submitted to your Academic Advisor." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> RegisteredCourses()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var semester = await GetCurrentSemesterAsync();
            var reg = await _registrationService.GetCurrentRegistrationAsync(student.Id, semester.Id);
            ViewBag.Student = student;
            return View(reg);
        }

        public async Task<IActionResult> RegistrationConfirmation(int? id)
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            StudentRegistration? reg;
            if (id.HasValue)
            {
                reg = await _registrationService.GetRegistrationByIdAsync(id.Value);
            }
            else
            {
                var semester = await GetCurrentSemesterAsync();
                reg = await _registrationService.GetCurrentRegistrationAsync(student.Id, semester.Id);
            }

            if (reg == null)
            {
                TempData["ErrorMessage"] = "No registration record found for this semester.";
                return RedirectToAction(nameof(CourseRegistration));
            }

            return View(reg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizeRegistration(int registrationId, bool declarationAccepted)
        {
            try
            {
                await _registrationService.FinalizeRegistrationAsync(registrationId, declarationAccepted);
                TempData["SuccessMessage"] = "Official course registration confirmed! Your academic schedule is now locked.";
                return RedirectToAction(nameof(RegistrationConfirmation), new { id = registrationId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(RegisteredCourses));
            }
        }

        public async Task<IActionResult> AddDrop()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var semester = await GetCurrentSemesterAsync();
            var reg = await _registrationService.GetCurrentRegistrationAsync(student.Id, semester.Id);
            var offerings = await _courseService.GetActiveOfferingsAsync(semester.Id);

            ViewBag.Student = student;
            ViewBag.Offerings = offerings;
            return View(reg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestAddDrop(int registrationId, ChangeType type, int offeringId, int? replacementOfferingId, string reason)
        {
            await _registrationService.RequestAddDropAsync(registrationId, type, offeringId, replacementOfferingId, reason);
            TempData["SuccessMessage"] = "Add/Drop/Withdrawal change request submitted for departmental review.";
            return RedirectToAction(nameof(AddDrop));
        }

        public async Task<IActionResult> Waitlist()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var waitlists = await _registrationService.GetStudentWaitlistAsync(student.Id);
            return View(waitlists);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> JoinWaitlist(int offeringId)
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var entry = await _registrationService.JoinWaitlistAsync(student.Id, offeringId);
            TempData["SuccessMessage"] = $"You have joined the waitlist at Position #{entry.Position}.";
            return RedirectToAction(nameof(Waitlist));
        }

        public async Task<IActionResult> Timetable()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var semester = await GetCurrentSemesterAsync();
            var reg = await _registrationService.GetCurrentRegistrationAsync(student.Id, semester.Id);

            // MANDATORY OOP ARRAY: WeeklyTimetableMatrix demonstration
            var matrix = new WeeklyTimetableMatrix();
            if (reg != null)
            {
                foreach (var item in reg.Items.Where(i => i.Status == RegistrationItemStatus.Registered))
                {
                    if (item.CourseOffering != null)
                    {
                        var slot = new TimetableSlot
                        {
                            CourseOfferingId = item.CourseOffering.Id,
                            CourseOffering = item.CourseOffering,
                            Classroom = item.CourseOffering.Classroom,
                            Building = item.CourseOffering.Building,
                            StartTime = item.CourseOffering.StartTime,
                            EndTime = item.CourseOffering.EndTime
                        };

                        // Map days to 0..4 (Mon..Fri)
                        var days = (item.CourseOffering.ScheduleDays ?? "").Split(',');
                        foreach (var d in days)
                        {
                            int dayIdx = d.Trim().ToLower() switch
                            {
                                "mon" => 0,
                                "tue" => 1,
                                "wed" => 2,
                                "thu" => 3,
                                "fri" => 4,
                                _ => -1
                            };

                            if (dayIdx >= 0)
                            {
                                int periodIdx = Math.Clamp((int)slot.StartTime.TotalHours - 8, 0, 7);
                                matrix.AssignSlot(dayIdx, periodIdx, slot);
                            }
                        }
                    }
                }
            }

            ViewBag.TimetableMatrix = matrix;
            ViewBag.Registration = reg;
            return View();
        }

        public async Task<IActionResult> FeeDetails()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var invoices = await _financeService.GetStudentInvoicesAsync(student.Id);
            ViewBag.Student = student;
            return View(invoices);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PaySandboxFee(int invoiceId, decimal amount, string paymentMethod)
        {
            try
            {
                var payment = await _financeService.ProcessSandboxPaymentAsync(invoiceId, amount, paymentMethod);
                TempData["SuccessMessage"] = $"Payment successful! Reference: {payment.TransactionReference}. Invoice balance cleared.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(FeeDetails));
        }

        public async Task<IActionResult> AcademicRecords()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var records = await _studentService.GetAcademicRecordsAsync(student.Id);
            ViewBag.Student = student;
            return View(records);
        }

        public async Task<IActionResult> Documents()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            var requests = await _studentService.GetStudentDocumentRequestsAsync(student.Id);
            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestDocument(DocumentType type, string purpose)
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound();

            await _studentService.RequestDocumentAsync(student.Id, type, purpose);
            TempData["SuccessMessage"] = "Official document request submitted to Academic Registrar.";
            return RedirectToAction(nameof(Documents));
        }

        public async Task<IActionResult> Notifications()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var notifs = await _notificationService.GetUserNotificationsAsync(user.Id);
            return View(notifs);
        }
    }
}
