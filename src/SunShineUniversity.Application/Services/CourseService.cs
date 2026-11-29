using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IApplicationDbContext _context;

        public CourseService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllCoursesAsync(string? search = null, int? departmentId = null, int? semester = null, CourseCategory? category = null)
        {
            var query = _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Prerequisites)
                    .ThenInclude(p => p.PrerequisiteCourse)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(c => c.Code.ToLower().Contains(term) || c.Title.ToLower().Contains(term) || c.Description.ToLower().Contains(term));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(c => c.DepartmentId == departmentId.Value);
            }

            if (semester.HasValue && semester.Value > 0)
            {
                query = query.Where(c => c.TargetSemester == semester.Value);
            }

            if (category.HasValue)
            {
                query = query.Where(c => c.Category == category.Value);
            }

            return await query.OrderBy(c => c.Code).ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Prerequisites)
                    .ThenInclude(p => p.PrerequisiteCourse)
                .Include(c => c.Offerings)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<CourseOffering>> GetActiveOfferingsAsync(int semesterId, string? search = null, int? departmentId = null)
        {
            var query = _context.CourseOfferings
                .Include(co => co.Course)
                    .ThenInclude(c => c!.Department)
                .Include(co => co.Course)
                    .ThenInclude(c => c!.Prerequisites)
                        .ThenInclude(p => p.PrerequisiteCourse)
                .Include(co => co.Faculty)
                .Include(co => co.Semester)
                .Where(co => co.SemesterId == semesterId && co.IsOpenForRegistration);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(co => co.Course!.Code.ToLower().Contains(term) || co.Course.Title.ToLower().Contains(term));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(co => co.Course!.DepartmentId == departmentId.Value);
            }

            return await query.OrderBy(co => co.Course!.Code).ToListAsync();
        }

        public async Task<CourseOffering?> GetOfferingByIdAsync(int id)
        {
            return await _context.CourseOfferings
                .Include(co => co.Course)
                    .ThenInclude(c => c!.Department)
                .Include(co => co.Course)
                    .ThenInclude(c => c!.Prerequisites)
                        .ThenInclude(p => p.PrerequisiteCourse)
                .Include(co => co.Faculty)
                .Include(co => co.Semester)
                .FirstOrDefaultAsync(co => co.Id == id);
        }

        public async Task<bool> CreateCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateCourseAsync(Course course)
        {
            _context.Courses.Update(course);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CreateOfferingAsync(CourseOffering offering)
        {
            _context.CourseOfferings.Add(offering);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
