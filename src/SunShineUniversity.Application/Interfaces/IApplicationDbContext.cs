using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Domain.Entities;

namespace SunShineUniversity.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Person> Persons { get; }
        DbSet<Student> Students { get; }
        DbSet<Faculty> Faculties { get; }
        DbSet<AcademicAdvisor> AcademicAdvisors { get; }
        DbSet<Administrator> Administrators { get; }

        DbSet<Department> Departments { get; }
        DbSet<Programme> Programmes { get; }
        DbSet<Course> Courses { get; }
        DbSet<CoursePrerequisite> CoursePrerequisites { get; }
        DbSet<AcademicYear> AcademicYears { get; }
        DbSet<Semester> Semesters { get; }
        DbSet<RegistrationPeriod> RegistrationPeriods { get; }
        DbSet<CourseOffering> CourseOfferings { get; }
        DbSet<CourseSection> CourseSections { get; }
        DbSet<TimetableSlot> TimetableSlots { get; }

        DbSet<AdmissionApplication> AdmissionApplications { get; }
        DbSet<StudentRegistration> StudentRegistrations { get; }
        DbSet<RegistrationItem> RegistrationItems { get; }
        DbSet<WaitlistEntry> WaitlistEntries { get; }
        DbSet<RegistrationHold> RegistrationHolds { get; }
        DbSet<RegistrationChangeRequest> RegistrationChangeRequests { get; }
        DbSet<StudentAcademicRecord> StudentAcademicRecords { get; }

        DbSet<FeeStructure> FeeStructures { get; }
        DbSet<StudentInvoice> StudentInvoices { get; }
        DbSet<PaymentRecord> PaymentRecords { get; }

        DbSet<AttendanceRecord> AttendanceRecords { get; }
        DbSet<DocumentRequest> DocumentRequests { get; }
        DbSet<Announcement> Announcements { get; }
        DbSet<Notification> Notifications { get; }
        DbSet<AuditLog> AuditLogs { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
