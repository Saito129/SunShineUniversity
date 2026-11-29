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
    }
}
