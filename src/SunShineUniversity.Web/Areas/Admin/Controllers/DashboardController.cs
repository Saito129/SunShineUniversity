using System;
using System.Linq;
using System.Security.Cryptography;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStudentStatus(int id, StudentStatus status)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record not found.";
                return RedirectToAction(nameof(Students));
            }

            if (await _studentService.UpdateStudentStatusAsync(id, status))
            {
                var admin = await _userManager.GetUserAsync(User);
                _context.AuditLogs.Add(new AuditLog
                {
                    UserId = admin?.Id ?? string.Empty,
                    UserEmail = admin?.Email ?? "admin@sunshine.edu",
                    Action = "UpdateStudentStatus",
                    EntityName = "Student",
                    EntityId = id.ToString(),
                    Details = $"Updated status of {student.FullName} ({student.StudentNumber}) to {status}."
                });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Updated status for '{student.FullName}' ({student.StudentNumber}) to {status}.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to update student status.";
            }

            return RedirectToAction(nameof(StudentDetails), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveStudent(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record not found.";
                return RedirectToAction(nameof(Students));
            }

            string fullName = student.FullName;
            string studentNumber = student.StudentNumber;
            string userId = student.UserId;

            if (await _studentService.RemoveStudentAsync(id))
            {
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    var appUser = await _userManager.FindByIdAsync(userId);
                    if (appUser != null)
                    {
                        await _userManager.DeleteAsync(appUser);
                    }
                }

                var admin = await _userManager.GetUserAsync(User);
                _context.AuditLogs.Add(new AuditLog
                {
                    UserId = admin?.Id ?? string.Empty,
                    UserEmail = admin?.Email ?? "admin@sunshine.edu",
                    Action = "RemoveStudent",
                    EntityName = "Student",
                    EntityId = id.ToString(),
                    Details = $"Removed student {fullName} ({studentNumber}) and cleaned up associated records."
                });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Student '{fullName}' ({studentNumber}) has been removed from the system.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Unable to remove student '{fullName}'.";
            }

            return RedirectToAction(nameof(Students));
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

        private static string GenerateTemporaryPassword(string studentNumber)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
            Span<char> suffix = stackalloc char[4];
            for (int i = 0; i < suffix.Length; i++)
            {
                suffix[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
            }

            string rollSuffix = studentNumber.Split('-').LastOrDefault() ?? "2026";
            return $"SSU@{rollSuffix}#{new string(suffix)}";
        }

        private async Task<(string LoginEmail, string TempPassword, bool CreatedNew)> ProvisionOrResetStudentAccountAsync(
            Domain.Entities.Student student,
            bool resetIfExists)
        {
            ApplicationUser? existingUser = null;
            if (!string.IsNullOrWhiteSpace(student.UserId))
            {
                existingUser = await _userManager.FindByIdAsync(student.UserId);
            }
            existingUser ??= await _userManager.FindByEmailAsync(student.Email);

            string tempPassword = GenerateTemporaryPassword(student.StudentNumber);

            if (existingUser != null)
            {
                if (string.IsNullOrWhiteSpace(student.UserId) || existingUser.PersonId != student.Id)
                {
                    await _studentService.LinkUserAccountAsync(student.Id, existingUser.Id, existingUser.Email);
                    existingUser.PersonId = student.Id;
                    await _userManager.UpdateAsync(existingUser);
                }

                if (!await _userManager.IsInRoleAsync(existingUser, "Student"))
                {
                    await _userManager.AddToRoleAsync(existingUser, "Student");
                }

                if (resetIfExists)
                {
                    if (await _userManager.HasPasswordAsync(existingUser))
                    {
                        var removeRes = await _userManager.RemovePasswordAsync(existingUser);
                        if (!removeRes.Succeeded)
                        {
                            throw new InvalidOperationException(string.Join("; ", removeRes.Errors.Select(e => e.Description)));
                        }
                    }

                    var addRes = await _userManager.AddPasswordAsync(existingUser, tempPassword);
                    if (!addRes.Succeeded)
                    {
                        throw new InvalidOperationException(string.Join("; ", addRes.Errors.Select(e => e.Description)));
                    }
                }

                return (existingUser.Email ?? student.Email, resetIfExists ? tempPassword : string.Empty, false);
            }

            string candidateEmail = string.IsNullOrWhiteSpace(student.Email)
                ? $"{student.StudentNumber.ToLowerInvariant()}@sunshine.edu"
                : student.Email.Trim();

            if (await _userManager.FindByEmailAsync(candidateEmail) != null)
            {
                candidateEmail = $"{student.StudentNumber.ToLowerInvariant()}@sunshine.edu";
            }

            var newUser = new ApplicationUser
            {
                UserName = candidateEmail,
                Email = candidateEmail,
                FullName = student.FullName,
                UserRole = "Student",
                PersonId = student.Id,
                EmailConfirmed = true,
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(newUser, tempPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }

            await _userManager.AddToRoleAsync(newUser, "Student");
            await _studentService.LinkUserAccountAsync(student.Id, newUser.Id, candidateEmail);

            _context.Notifications.Add(new Notification
            {
                UserId = newUser.Id,
                Title = "Welcome to Sun Shine University",
                Message = $"Your unique student portal login is active (Student ID: {student.StudentNumber}). Visit My Profile to customize your login email or password.",
                Type = "Success",
                ActionUrl = "/Student/Dashboard/Profile"
            });
            await _context.SaveChangesAsync();

            return (candidateEmail, tempPassword, true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptApplicant(int id)
        {
            try
            {
                var student = await _admissionService.ConvertApplicantToStudentAsync(id);
                var (loginEmail, tempPassword, createdNew) = await ProvisionOrResetStudentAccountAsync(student, resetIfExists: false);

                var admin = await _userManager.GetUserAsync(User);
                var app = await _context.AdmissionApplications.FindAsync(id);
                if (app != null && !string.IsNullOrEmpty(tempPassword))
                {
                    app.ReviewedBy = admin?.FullName ?? "Administrator";
                    app.DecisionDate = DateTime.UtcNow;
                    app.AdminReviewRemarks = $"Accepted & Enrolled | Student ID: {student.StudentNumber} | Login Email: {loginEmail} | Initial Password: {tempPassword}";
                    await _context.SaveChangesAsync();
                }

                _context.AuditLogs.Add(new AuditLog
                {
                    UserId = admin?.Id ?? string.Empty,
                    UserEmail = admin?.Email ?? "admin@sunshine.edu",
                    Action = "AcceptApplicant",
                    EntityName = "AdmissionApplication",
                    EntityId = id.ToString(),
                    Details = $"Accepted applicant into Student {student.FullName} ({student.StudentNumber}), login account {(createdNew ? "provisioned" : "linked")} ({loginEmail})."
                });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Applicant accepted! Student ID {student.StudentNumber} and unique login credentials have been created.";
                TempData["ProvisionedStudentName"] = student.FullName;
                TempData["ProvisionedStudentNumber"] = student.StudentNumber;
                TempData["ProvisionedEmail"] = loginEmail;
                if (!string.IsNullOrEmpty(tempPassword))
                {
                    TempData["ProvisionedTempPassword"] = tempPassword;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Admissions));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProvisionStudentCredentials(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record not found.";
                return RedirectToAction(nameof(Students));
            }

            try
            {
                var (loginEmail, tempPassword, createdNew) = await ProvisionOrResetStudentAccountAsync(student, resetIfExists: true);
                var admin = await _userManager.GetUserAsync(User);
                _context.AuditLogs.Add(new AuditLog
                {
                    UserId = admin?.Id ?? string.Empty,
                    UserEmail = admin?.Email ?? "admin@sunshine.edu",
                    Action = createdNew ? "ProvisionCredentials" : "ResetCredentials",
                    EntityName = "Student",
                    EntityId = id.ToString(),
                    Details = $"{(createdNew ? "Provisioned" : "Reset")} login credentials for {student.FullName} ({student.StudentNumber})."
                });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Login credentials {(createdNew ? "provisioned" : "reset")} for {student.FullName} ({student.StudentNumber}).";
                TempData["ProvisionedStudentName"] = student.FullName;
                TempData["ProvisionedStudentNumber"] = student.StudentNumber;
                TempData["ProvisionedEmail"] = loginEmail;
                TempData["ProvisionedTempPassword"] = tempPassword;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(StudentDetails), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectApplicant(int id, string? remarks = null)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                string reviewedBy = user?.FullName ?? "Administrator";
                string reviewRemarks = string.IsNullOrWhiteSpace(remarks)
                    ? "Application rejected by Admissions Administration."
                    : remarks.Trim();

                bool updated = await _admissionService.ReviewApplicationAsync(id, ApplicationStatus.Rejected, reviewRemarks, reviewedBy);
                if (updated)
                {
                    _context.AuditLogs.Add(new AuditLog
                    {
                        UserId = user?.Id ?? string.Empty,
                        UserEmail = user?.Email ?? "admin@sunshine.edu",
                        Action = "RejectApplication",
                        EntityName = "AdmissionApplication",
                        EntityId = id.ToString(),
                        Details = $"Rejected admission application ID {id}. Remarks: {reviewRemarks}"
                    });
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Admission application has been rejected.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Admission application not found.";
                }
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
