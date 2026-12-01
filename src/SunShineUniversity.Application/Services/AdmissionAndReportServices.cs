using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.DTOs;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IApplicationDbContext _context;

        public NotificationService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendNotificationAsync(string userId, string title, string message, string type = "Info", string actionUrl = "")
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                ActionUrl = actionUrl,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(20)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Announcement>> GetActiveAnnouncementsAsync(string role = "All")
        {
            return await _context.Announcements
                .Where(a => a.IsActive && (a.TargetRole == "All" || a.TargetRole == role))
                .OrderBy(a => a.Priority)
                .ThenByDescending(a => a.PublishedDate)
                .ToListAsync();
        }

        public async Task<bool> CreateAnnouncementAsync(Announcement announcement)
        {
            _context.Announcements.Add(announcement);
            return await _context.SaveChangesAsync() > 0;
        }
    }

    public class ReportService : IReportService
    {
        private readonly IApplicationDbContext _context;

        public ReportService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdminDashboardMetricsDto> GetAdminMetricsAsync()
        {
            var dto = new AdminDashboardMetricsDto
            {
                TotalStudents = await _context.Students.CountAsync(),
                TotalFaculty = await _context.Faculties.CountAsync(),
                TotalDepartments = await _context.Departments.CountAsync(),
                TotalProgrammes = await _context.Programmes.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalActiveRegistrations = await _context.StudentRegistrations.CountAsync(r => r.IsFinalized),
                PendingAdvisorApprovals = await _context.StudentRegistrations.CountAsync(r => r.AdvisorApprovalStatus == ApprovalStatus.Pending),
                TotalApplicants = await _context.AdmissionApplications.CountAsync(),
                TotalFeeCollected = await _context.PaymentRecords.Where(p => p.Status == PaymentStatus.Successful).SumAsync(p => p.Amount),
                OutstandingFeeBalance = await _context.StudentInvoices.Where(i => i.Status != InvoiceStatus.Paid).SumAsync(i => i.TotalAmount - i.PaidAmount)
            };

            // Department distribution for Chart.js
            var deptData = await _context.Departments
                .Select(d => new { d.Code, StudentCount = d.Students.Count })
                .ToListAsync();

            dto.DepartmentLabels = deptData.Select(d => d.Code).ToList();
            dto.DepartmentStudentCounts = deptData.Select(d => d.StudentCount).ToList();

            // Registration statuses
            var regStatuses = await _context.StudentRegistrations
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            dto.RegistrationStatusLabels = regStatuses.Select(r => r.Status).ToList();
            dto.RegistrationStatusCounts = regStatuses.Select(r => r.Count).ToList();

            return dto;
        }

        public async Task<StudentDashboardMetricsDto> GetStudentMetricsAsync(int studentId, int semesterId)
        {
            var student = await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Include(s => s.AcademicAdvisor)
                .FirstAsync(s => s.Id == studentId);

            var semester = await _context.Semesters.FindAsync(semesterId) ?? new Semester { Name = "Current" };

            var currentReg = await _context.StudentRegistrations
                .Include(r => r.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .Include(r => r.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Faculty)
                .FirstOrDefaultAsync(r => r.StudentId == studentId && r.SemesterId == semesterId);

            var holds = await _context.RegistrationHolds
                .Where(h => h.StudentId == studentId && !h.IsResolved)
                .ToListAsync();

            var unpaidBalance = await _context.StudentInvoices
                .Where(i => i.StudentId == studentId && i.Status != InvoiceStatus.Paid)
                .SumAsync(i => i.TotalAmount - i.PaidAmount);

            var announcements = await _context.Announcements
                .Where(a => a.IsActive && (a.TargetRole == "All" || a.TargetRole == "Student"))
                .OrderBy(a => a.Priority)
                .Take(5)
                .ToListAsync();

            var enrolledOfferings = currentReg?.Items
                .Where(i => i.Status == RegistrationItemStatus.Registered && i.CourseOffering != null)
                .Select(i => i.CourseOffering!)
                .ToList() ?? new List<CourseOffering>();

            return new StudentDashboardMetricsDto
            {
                Student = student,
                CurrentSemester = semester,
                CurrentRegistration = currentReg,
                RegisteredCoursesCount = enrolledOfferings.Count,
                RegisteredCredits = enrolledOfferings.Sum(o => o.Course?.Credits ?? 0),
                OutstandingBalance = unpaidBalance,
                ActiveHoldsCount = holds.Count,
                ActiveHolds = holds,
                Announcements = announcements,
                EnrolledOfferings = enrolledOfferings
            };
        }

        public async Task<FacultyDashboardMetricsDto> GetFacultyMetricsAsync(int facultyId, int semesterId)
        {
            var faculty = await _context.Faculties
                .Include(f => f.Department)
                .FirstAsync(f => f.Id == facultyId);

            var offerings = await _context.CourseOfferings
                .Include(co => co.Course)
                .Where(co => co.FacultyId == facultyId && co.SemesterId == semesterId)
                .ToListAsync();

            var announcements = await _context.Announcements
                .Where(a => a.IsActive && (a.TargetRole == "All" || a.TargetRole == "Faculty"))
                .OrderBy(a => a.Priority)
                .Take(5)
                .ToListAsync();

            return new FacultyDashboardMetricsDto
            {
                Faculty = faculty,
                AssignedOfferings = offerings,
                TotalEnrolledStudents = offerings.Sum(o => o.EnrolledCount),
                PendingRequestsCount = 0,
                Announcements = announcements
            };
        }

        public async Task<AdvisorDashboardMetricsDto> GetAdvisorMetricsAsync(int advisorId)
        {
            var advisor = await _context.AcademicAdvisors
                .Include(a => a.Department)
                .FirstAsync(a => a.Id == advisorId);

            var advised = await _context.Students
                .Include(s => s.Programme)
                .Where(s => s.AcademicAdvisorId == advisorId)
                .ToListAsync();

            var pending = await _context.StudentRegistrations
                .Include(r => r.Student)
                    .ThenInclude(s => s!.Programme)
                .Include(r => r.Semester)
                .Include(r => r.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .Where(r => r.AdvisorId == advisorId && r.AdvisorApprovalStatus == ApprovalStatus.Pending)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return new AdvisorDashboardMetricsDto
            {
                Advisor = advisor,
                TotalAdvisedStudents = advised.Count,
                PendingApprovalsCount = pending.Count,
                PendingRegistrations = pending,
                AdvisedStudents = advised
            };
        }
    }

    public class AdmissionService : IAdmissionService
    {
        private readonly IApplicationDbContext _context;

        public AdmissionService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdmissionApplication> SubmitApplicationAsync(AdmissionApplication application)
        {
            application.ApplicationNumber = $"SSU-APP-{DateTime.UtcNow.Year}-{new Random().Next(10000, 99999)}";
            application.Status = ApplicationStatus.Submitted;
            application.SubmissionDate = DateTime.UtcNow;

            _context.AdmissionApplications.Add(application);
            await _context.SaveChangesAsync();
            return application;
        }

        public async Task<AdmissionApplication?> GetApplicationByNumberAsync(string appNumber)
        {
            return await _context.AdmissionApplications
                .Include(a => a.Programme)
                    .ThenInclude(p => p!.Department)
                .Include(a => a.ConvertedStudent)
                .FirstOrDefaultAsync(a => a.ApplicationNumber == appNumber.Trim());
        }

        public async Task<List<AdmissionApplication>> GetAllApplicationsAsync(ApplicationStatus? status = null)
        {
            var query = _context.AdmissionApplications
                .Include(a => a.Programme)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            return await query.OrderByDescending(a => a.SubmissionDate).ToListAsync();
        }

        public async Task<bool> ReviewApplicationAsync(int applicationId, ApplicationStatus status, string remarks, string reviewedBy)
        {
            var app = await _context.AdmissionApplications.FindAsync(applicationId);
            if (app == null) return false;

            if (app.Status == ApplicationStatus.Accepted && status == ApplicationStatus.Rejected)
            {
                throw new InvalidOperationException("Accepted applications already converted to an enrolled student cannot be rejected. Remove the student record instead.");
            }

            app.Status = status;
            app.AdminReviewRemarks = remarks;
            app.ReviewedBy = reviewedBy;
            app.DecisionDate = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Student> ConvertApplicantToStudentAsync(int applicationId)
        {
            var app = await _context.AdmissionApplications
                .Include(a => a.Programme)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (app == null) throw new InvalidOperationException("Application not found.");
            if (app.Status == ApplicationStatus.Rejected)
            {
                throw new InvalidOperationException("A rejected application cannot be accepted and converted into an enrolled student.");
            }
            if (app.ConvertedStudentId.HasValue)
            {
                var existingStudent = await _context.Students.FindAsync(app.ConvertedStudentId.Value);
                if (existingStudent != null) return existingStudent;
            }

            // Assign an advisor in the department
            var advisor = await _context.AcademicAdvisors.FirstOrDefaultAsync(a => a.AssignedDepartmentId == app.Programme!.DepartmentId)
                ?? await _context.AcademicAdvisors.FirstOrDefaultAsync();

            string studentNumber;
            do
            {
                studentNumber = $"SSU-{DateTime.UtcNow.Year}-{Random.Shared.Next(100, 9999):D3}";
            } while (await _context.Students.AnyAsync(s => s.StudentNumber == studentNumber));

            var student = new Student
            {
                FullName = app.FullName,
                Email = app.Email,
                PhoneNumber = app.PhoneNumber,
                Address = app.Address,
                Gender = app.Gender,
                DateOfBirth = app.DateOfBirth,
                StudentNumber = studentNumber,
                ProgrammeId = app.ProgrammeId,
                DepartmentId = app.Programme!.DepartmentId,
                CurrentSemester = 1,
                AdmissionYear = DateTime.UtcNow.Year,
                StudentStatus = StudentStatus.Active,
                AcademicAdvisorId = advisor?.Id
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            app.ConvertedStudentId = student.Id;
            app.Status = ApplicationStatus.Accepted;
            await _context.SaveChangesAsync();

            return student;
        }
    }
}
