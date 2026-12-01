using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IApplicationDbContext _context;

        public StudentService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetStudentByUserIdAsync(string userId)
        {
            return await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Include(s => s.AcademicAdvisor)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Include(s => s.AcademicAdvisor)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student?> GetStudentByStudentNumberAsync(string studentNumber)
        {
            return await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Include(s => s.AcademicAdvisor)
                .FirstOrDefaultAsync(s => s.StudentNumber == studentNumber);
        }

        public async Task<List<Student>> GetAllStudentsAsync(int? programmeId = null, int? departmentId = null, string? search = null)
        {
            var query = _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Include(s => s.AcademicAdvisor)
                .AsQueryable();

            if (programmeId.HasValue && programmeId.Value > 0)
                query = query.Where(s => s.ProgrammeId == programmeId.Value);

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(s => s.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(s => s.FullName.ToLower().Contains(term) || s.StudentNumber.ToLower().Contains(term) || s.Email.ToLower().Contains(term));
            }

            return await query.OrderBy(s => s.StudentNumber).ToListAsync();
        }

        public async Task<List<StudentAcademicRecord>> GetAcademicRecordsAsync(int studentId)
        {
            return await _context.StudentAcademicRecords
                .Include(sar => sar.Course)
                .Include(sar => sar.Semester)
                .Where(sar => sar.StudentId == studentId)
                .OrderBy(sar => sar.SemesterNumber)
                .ThenBy(sar => sar.Course!.Code)
                .ToListAsync();
        }

        public async Task<List<RegistrationHold>> GetStudentHoldsAsync(int studentId)
        {
            return await _context.RegistrationHolds
                .Where(rh => rh.StudentId == studentId && !rh.IsResolved)
                .OrderByDescending(rh => rh.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> RequestDocumentAsync(int studentId, DocumentType type, string purpose)
        {
            var docReq = new DocumentRequest
            {
                StudentId = studentId,
                DocumentType = type,
                Purpose = purpose,
                Status = ApprovalStatus.Pending,
                RequestDate = DateTime.UtcNow,
                CertificateNumber = $"SSU-DOC-{DateTime.UtcNow.Year}-{new Random().Next(1000, 9999)}"
            };

            _context.DocumentRequests.Add(docReq);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<DocumentRequest>> GetStudentDocumentRequestsAsync(int studentId)
        {
            return await _context.DocumentRequests
                .Where(dr => dr.StudentId == studentId)
                .OrderByDescending(dr => dr.RequestDate)
                .ToListAsync();
        }

        public async Task<bool> UpdateProfileAsync(int studentId, string phone, string address, string guardianName, string guardianPhone)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return false;

            student.PhoneNumber = phone;
            student.Address = address;
            student.GuardianName = guardianName;
            student.GuardianPhone = guardianPhone;
            student.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateLoginEmailAsync(int studentId, string newEmail)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return false;

            student.Email = newEmail.Trim();
            student.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> LinkUserAccountAsync(int studentId, string userId, string? emailOverride = null)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return false;

            student.UserId = userId;
            if (!string.IsNullOrWhiteSpace(emailOverride))
            {
                student.Email = emailOverride.Trim();
            }
            student.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateStudentStatusAsync(int studentId, StudentStatus status)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return false;

            student.StudentStatus = status;
            student.UpdatedAt = DateTime.UtcNow;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoveStudentAsync(int studentId)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == studentId);
            if (student == null) return false;

            // 1. Clean up registrations, items, change requests, and release finalized seats
            var registrations = await _context.StudentRegistrations
                .Include(r => r.Items)
                    .ThenInclude(i => i.CourseOffering)
                .Include(r => r.ChangeRequests)
                .Where(r => r.StudentId == studentId)
                .ToListAsync();

            foreach (var reg in registrations)
            {
                if (reg.IsFinalized)
                {
                    foreach (var item in reg.Items)
                    {
                        if (item.Status == RegistrationItemStatus.Registered &&
                            item.CourseOffering != null &&
                            item.CourseOffering.EnrolledCount > 0)
                        {
                            item.CourseOffering.EnrolledCount--;
                        }
                    }
                }

                if (reg.ChangeRequests.Any())
                {
                    _context.RegistrationChangeRequests.RemoveRange(reg.ChangeRequests);
                }

                if (reg.Items.Any())
                {
                    _context.RegistrationItems.RemoveRange(reg.Items);
                }
            }

            if (registrations.Any())
            {
                _context.StudentRegistrations.RemoveRange(registrations);
            }

            // 2. Clean up dependent academic, attendance, waitlist, hold, and document records
            var waitlists = await _context.WaitlistEntries.Where(w => w.StudentId == studentId).ToListAsync();
            if (waitlists.Any()) _context.WaitlistEntries.RemoveRange(waitlists);

            var attendance = await _context.AttendanceRecords.Where(a => a.StudentId == studentId).ToListAsync();
            if (attendance.Any()) _context.AttendanceRecords.RemoveRange(attendance);

            var docRequests = await _context.DocumentRequests.Where(d => d.StudentId == studentId).ToListAsync();
            if (docRequests.Any()) _context.DocumentRequests.RemoveRange(docRequests);

            var holds = await _context.RegistrationHolds.Where(h => h.StudentId == studentId).ToListAsync();
            if (holds.Any()) _context.RegistrationHolds.RemoveRange(holds);

            var academicRecords = await _context.StudentAcademicRecords.Where(ar => ar.StudentId == studentId).ToListAsync();
            if (academicRecords.Any()) _context.StudentAcademicRecords.RemoveRange(academicRecords);

            // 3. Clean up billing records (payments before invoices)
            var invoices = await _context.StudentInvoices
                .Include(i => i.Payments)
                .Where(i => i.StudentId == studentId)
                .ToListAsync();

            foreach (var inv in invoices)
            {
                if (inv.Payments.Any())
                {
                    _context.PaymentRecords.RemoveRange(inv.Payments);
                }
            }

            if (invoices.Any())
            {
                _context.StudentInvoices.RemoveRange(invoices);
            }

            // 4. Detach any converted AdmissionApplication reference (NoAction FK)
            var convertedApps = await _context.AdmissionApplications
                .Where(a => a.ConvertedStudentId == studentId)
                .ToListAsync();

            foreach (var app in convertedApps)
            {
                app.ConvertedStudentId = null;
                app.Status = ApplicationStatus.Withdrawn;
                app.AdminReviewRemarks = "Enrolled student record removed by Administration.";
                app.DecisionDate = DateTime.UtcNow;
            }

            // 5. Clean up notifications linked to the student's Identity user
            if (!string.IsNullOrWhiteSpace(student.UserId))
            {
                var notifications = await _context.Notifications
                    .Where(n => n.UserId == student.UserId)
                    .ToListAsync();
                if (notifications.Any())
                {
                    _context.Notifications.RemoveRange(notifications);
                }
            }

            _context.Students.Remove(student);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
