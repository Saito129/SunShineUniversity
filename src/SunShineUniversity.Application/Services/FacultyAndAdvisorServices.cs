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
    public class FacultyService : IFacultyService
    {
        private readonly IApplicationDbContext _context;

        public FacultyService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Faculty?> GetFacultyByUserIdAsync(string userId)
        {
            return await _context.Faculties
                .Include(f => f.Department)
                .Include(f => f.AssignedOfferings)
                    .ThenInclude(o => o.Course)
                .FirstOrDefaultAsync(f => f.UserId == userId);
        }

        public async Task<Faculty?> GetFacultyByIdAsync(int id)
        {
            return await _context.Faculties
                .Include(f => f.Department)
                .Include(f => f.AssignedOfferings)
                    .ThenInclude(o => o.Course)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Faculty>> GetAllFacultyAsync(int? departmentId = null)
        {
            var query = _context.Faculties
                .Include(f => f.Department)
                .AsQueryable();

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(f => f.DepartmentId == departmentId.Value);

            return await query.OrderBy(f => f.FullName).ToListAsync();
        }

        public async Task<List<CourseOffering>> GetFacultyAssignedOfferingsAsync(int facultyId, int? semesterId = null)
        {
            var query = _context.CourseOfferings
                .Include(co => co.Course)
                .Include(co => co.Semester)
                .Where(co => co.FacultyId == facultyId);

            if (semesterId.HasValue)
                query = query.Where(co => co.SemesterId == semesterId.Value);

            return await query.OrderBy(co => co.Course!.Code).ToListAsync();
        }

        public async Task<List<Student>> GetCourseOfferingRosterAsync(int offeringId)
        {
            return await _context.RegistrationItems
                .Include(ri => ri.StudentRegistration)
                    .ThenInclude(sr => sr!.Student)
                        .ThenInclude(s => s!.Programme)
                .Where(ri => ri.CourseOfferingId == offeringId && ri.Status == RegistrationItemStatus.Registered)
                .Select(ri => ri.StudentRegistration!.Student!)
                .Distinct()
                .OrderBy(s => s.StudentNumber)
                .ToListAsync();
        }

        public async Task<bool> RecordAttendanceAsync(int offeringId, DateTime date, List<(int StudentId, bool IsPresent, string Remarks)> attendanceList)
        {
            foreach (var item in attendanceList)
            {
                var record = await _context.AttendanceRecords
                    .FirstOrDefaultAsync(ar => ar.CourseOfferingId == offeringId && ar.StudentId == item.StudentId && ar.ClassDate.Date == date.Date);

                if (record == null)
                {
                    record = new AttendanceRecord
                    {
                        CourseOfferingId = offeringId,
                        StudentId = item.StudentId,
                        ClassDate = date.Date,
                        IsPresent = item.IsPresent,
                        Remarks = item.Remarks
                    };
                    _context.AttendanceRecords.Add(record);
                }
                else
                {
                    record.IsPresent = item.IsPresent;
                    record.Remarks = item.Remarks;
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<AttendanceRecord>> GetAttendanceHistoryAsync(int offeringId, DateTime? date = null)
        {
            var query = _context.AttendanceRecords
                .Include(ar => ar.Student)
                .Where(ar => ar.CourseOfferingId == offeringId);

            if (date.HasValue)
                query = query.Where(ar => ar.ClassDate.Date == date.Value.Date);

            return await query.OrderByDescending(ar => ar.ClassDate).ToListAsync();
        }
    }

    public class AcademicAdvisorService : IAcademicAdvisorService
    {
        private readonly IApplicationDbContext _context;
        private readonly INotificationService _notificationService;

        public AcademicAdvisorService(IApplicationDbContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<AcademicAdvisor?> GetAdvisorByUserIdAsync(string userId)
        {
            return await _context.AcademicAdvisors
                .Include(a => a.Department)
                .Include(a => a.AdvisedStudents)
                .FirstOrDefaultAsync(a => a.UserId == userId);
        }

        public async Task<AcademicAdvisor?> GetAdvisorByIdAsync(int id)
        {
            return await _context.AcademicAdvisors
                .Include(a => a.Department)
                .Include(a => a.AdvisedStudents)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<AcademicAdvisor>> GetAllAdvisorsAsync()
        {
            return await _context.AcademicAdvisors
                .Include(a => a.Department)
                .Include(a => a.AdvisedStudents)
                .OrderBy(a => a.FullName)
                .ToListAsync();
        }

        public async Task<List<Student>> GetAssignedStudentsAsync(int advisorId)
        {
            return await _context.Students
                .Include(s => s.Programme)
                .Include(s => s.Department)
                .Where(s => s.AcademicAdvisorId == advisorId)
                .OrderBy(s => s.StudentNumber)
                .ToListAsync();
        }

        public async Task<List<StudentRegistration>> GetPendingRegistrationsAsync(int advisorId)
        {
            return await _context.StudentRegistrations
                .Include(sr => sr.Student)
                    .ThenInclude(s => s!.Programme)
                .Include(sr => sr.Semester)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .Where(sr => sr.AdvisorId == advisorId && sr.AdvisorApprovalStatus == ApprovalStatus.Pending)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ReviewRegistrationAsync(int registrationId, int advisorId, ApprovalStatus decision, string comments)
        {
            var reg = await _context.StudentRegistrations
                .Include(r => r.Student)
                .FirstOrDefaultAsync(r => r.Id == registrationId && r.AdvisorId == advisorId);

            if (reg == null) return false;

            reg.AdvisorApprovalStatus = decision;
            reg.AdvisorComments = comments;
            reg.AdvisorApprovalDate = DateTime.UtcNow;

            if (decision == ApprovalStatus.Approved)
            {
                reg.Status = RegistrationStatus.ApprovedByAdvisor;
                if (reg.Student?.UserId != null)
                {
                    await _notificationService.SendNotificationAsync(
                        reg.Student.UserId,
                        "Pre-Registration Plan Approved!",
                        $"Your Academic Advisor has approved your course registration plan. You may now review financial clearance and finalize your official registration.",
                        "Success",
                        $"/Student/RegistrationConfirmation/{reg.Id}");
                }
            }
            else if (decision == ApprovalStatus.Rejected)
            {
                reg.Status = RegistrationStatus.RejectedByAdvisor;
                if (reg.Student?.UserId != null)
                {
                    await _notificationService.SendNotificationAsync(
                        reg.Student.UserId,
                        "Registration Plan Requires Revision",
                        $"Your Academic Advisor has requested revisions: '{comments}'. Please update your selected course list.",
                        "Warning",
                        "/Student/CourseRegistration");
                }
            }
            else
            {
                reg.Status = RegistrationStatus.ChangesRequested;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<StudentRegistration?> GetRegistrationForReviewAsync(int registrationId)
        {
            return await _context.StudentRegistrations
                .Include(sr => sr.Student)
                    .ThenInclude(s => s!.Programme)
                .Include(sr => sr.Student)
                    .ThenInclude(s => s!.Department)
                .Include(sr => sr.Student)
                    .ThenInclude(s => s!.AcademicRecords)
                        .ThenInclude(ar => ar.Course)
                .Include(sr => sr.Semester)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Course)
                            .ThenInclude(c => c!.Prerequisites)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Faculty)
                .FirstOrDefaultAsync(sr => sr.Id == registrationId);
        }
    }
}
