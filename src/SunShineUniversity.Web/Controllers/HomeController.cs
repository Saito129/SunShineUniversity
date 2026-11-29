using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Web.Models;

namespace SunShineUniversity.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IApplicationDbContext _context;
        private readonly ICourseService _courseService;
        private readonly INotificationService _notificationService;

        public HomeController(IApplicationDbContext context, ICourseService courseService, INotificationService notificationService)
        {
            _context = context;
            _courseService = courseService;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Departments = await _context.Departments.Where(d => d.IsActive).ToListAsync();
            ViewBag.FeaturedProgrammes = await _context.Programmes.Include(p => p.Department).Where(p => p.IsActive).Take(4).ToListAsync();
            ViewBag.Announcements = await _notificationService.GetActiveAnnouncementsAsync("All");
            ViewBag.TotalCourses = await _context.Courses.CountAsync();
            ViewBag.TotalFaculty = await _context.Faculties.CountAsync();
            ViewBag.TotalStudents = await _context.Students.CountAsync();
            return View();
        }

        public async Task<IActionResult> About()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View();
        }

        public async Task<IActionResult> Academics()
        {
            var depts = await _context.Departments
                .Include(d => d.Programmes)
                .Include(d => d.Courses)
                .ToListAsync();
            return View(depts);
        }

        public async Task<IActionResult> Programmes(DegreeType? degreeType = null, int? departmentId = null)
        {
            var query = _context.Programmes.Include(p => p.Department).AsQueryable();

            if (degreeType.HasValue)
                query = query.Where(p => p.DegreeType == degreeType.Value);

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(p => p.DepartmentId == departmentId.Value);

            ViewBag.Departments = await _context.Departments.ToListAsync();
            ViewBag.SelectedDegree = degreeType;
            ViewBag.SelectedDept = departmentId;

            var programmes = await query.ToListAsync();
            return View(programmes);
        }

        public async Task<IActionResult> ProgrammeDetails(int id)
        {
            var programme = await _context.Programmes
                .Include(p => p.Department)
                    .ThenInclude(d => d!.Courses)
                .Include(p => p.FeeStructures)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (programme == null) return NotFound();

            return View(programme);
        }

        public async Task<IActionResult> Faculty(int? departmentId = null)
        {
            var query = _context.Faculties.Include(f => f.Department).AsQueryable();

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(f => f.DepartmentId == departmentId.Value);

            ViewBag.Departments = await _context.Departments.ToListAsync();
            var facultyList = await query.ToListAsync();
            return View(facultyList);
        }

        public IActionResult CampusLife()
        {
            return View();
        }

        public async Task<IActionResult> NewsEvents()
        {
            var announcements = await _notificationService.GetActiveAnnouncementsAsync("All");
            return View(announcements);
        }

        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
