using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Person Hierarchy (TPH)
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Faculty> Faculties => Set<Faculty>();
        public DbSet<AcademicAdvisor> AcademicAdvisors => Set<AcademicAdvisor>();
        public DbSet<Administrator> Administrators => Set<Administrator>();

        // Academic Structure
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Programme> Programmes => Set<Programme>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<CoursePrerequisite> CoursePrerequisites => Set<CoursePrerequisite>();
        public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
        public DbSet<Semester> Semesters => Set<Semester>();
        public DbSet<RegistrationPeriod> RegistrationPeriods => Set<RegistrationPeriod>();
        public DbSet<CourseOffering> CourseOfferings => Set<CourseOffering>();
        public DbSet<CourseSection> CourseSections => Set<CourseSection>();
        public DbSet<TimetableSlot> TimetableSlots => Set<TimetableSlot>();

        // Admissions
        public DbSet<AdmissionApplication> AdmissionApplications => Set<AdmissionApplication>();

        // Registration & Advising
        public DbSet<StudentRegistration> StudentRegistrations => Set<StudentRegistration>();
        public DbSet<RegistrationItem> RegistrationItems => Set<RegistrationItem>();
        public DbSet<WaitlistEntry> WaitlistEntries => Set<WaitlistEntry>();
        public DbSet<RegistrationHold> RegistrationHolds => Set<RegistrationHold>();
        public DbSet<RegistrationChangeRequest> RegistrationChangeRequests => Set<RegistrationChangeRequest>();
        public DbSet<StudentAcademicRecord> StudentAcademicRecords => Set<StudentAcademicRecord>();

        // Finance
        public DbSet<FeeStructure> FeeStructures => Set<FeeStructure>();
        public DbSet<StudentInvoice> StudentInvoices => Set<StudentInvoice>();
        public DbSet<PaymentRecord> PaymentRecords => Set<PaymentRecord>();

        // Communication & Records
        public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
        public DbSet<DocumentRequest> DocumentRequests => Set<DocumentRequest>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Person Table-Per-Hierarchy (TPH) Configuration
            builder.Entity<Person>()
                .ToTable("Persons")
                .HasDiscriminator<string>("PersonType")
                .HasValue<Student>("Student")
                .HasValue<Faculty>("Faculty")
                .HasValue<AcademicAdvisor>("AcademicAdvisor")
                .HasValue<Administrator>("Administrator");

            // 2. Decimal Precision Configurations
            builder.Entity<Student>()
                .Property(s => s.CGPA)
                .HasPrecision(3, 2);

            builder.Entity<Programme>()
                .Property(p => p.MaxCreditsPerSemester)
                .HasPrecision(4, 1);

            builder.Entity<Programme>()
                .Property(p => p.MinCreditsPerSemester)
                .HasPrecision(4, 1);

            builder.Entity<CoursePrerequisite>()
                .Property(cp => cp.MinimumGradeRequired)
                .HasPrecision(3, 2);

            builder.Entity<AdmissionApplication>()
                .Property(a => a.MarksOrCGPA)
                .HasPrecision(5, 2);

            builder.Entity<RegistrationItem>()
                .Property(ri => ri.EarnedGradePoints)
                .HasPrecision(3, 2);

            builder.Entity<StudentAcademicRecord>()
                .Property(sar => sar.Marks)
                .HasPrecision(5, 2);

            builder.Entity<StudentAcademicRecord>()
                .Property(sar => sar.GradePoints)
                .HasPrecision(3, 2);

            builder.Entity<FeeStructure>()
                .Property(f => f.TuitionFee)
                .HasPrecision(18, 2);

            builder.Entity<FeeStructure>()
                .Property(f => f.ExamFee)
                .HasPrecision(18, 2);

            builder.Entity<FeeStructure>()
                .Property(f => f.StudentServicesFee)
                .HasPrecision(18, 2);

            builder.Entity<FeeStructure>()
                .Property(f => f.LaboratoryFee)
                .HasPrecision(18, 2);

            builder.Entity<StudentInvoice>()
                .Property(i => i.TotalAmount)
                .HasPrecision(18, 2);

            builder.Entity<StudentInvoice>()
                .Property(i => i.PaidAmount)
                .HasPrecision(18, 2);

            builder.Entity<PaymentRecord>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            // 3. Relationships & Avoid Cascade Delete Cycles
            builder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Student>()
                .HasOne(s => s.Programme)
                .WithMany(p => p.Students)
                .HasForeignKey(s => s.ProgrammeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Student>()
                .HasOne(s => s.AcademicAdvisor)
                .WithMany(a => a.AdvisedStudents)
                .HasForeignKey(s => s.AcademicAdvisorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Faculty>()
                .HasOne(f => f.Department)
                .WithMany(d => d.FacultyMembers)
                .HasForeignKey(f => f.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CoursePrerequisite>()
                .HasOne(cp => cp.Course)
                .WithMany(c => c.Prerequisites)
                .HasForeignKey(cp => cp.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CoursePrerequisite>()
                .HasOne(cp => cp.PrerequisiteCourse)
                .WithMany()
                .HasForeignKey(cp => cp.PrerequisiteCourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CourseOffering>()
                .HasOne(co => co.Course)
                .WithMany(c => c.Offerings)
                .HasForeignKey(co => co.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CourseOffering>()
                .HasOne(co => co.Semester)
                .WithMany(s => s.CourseOfferings)
                .HasForeignKey(co => co.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CourseOffering>()
                .HasOne(co => co.Faculty)
                .WithMany(f => f.AssignedOfferings)
                .HasForeignKey(co => co.FacultyId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<StudentRegistration>()
                .HasOne(sr => sr.Student)
                .WithMany(s => s.Registrations)
                .HasForeignKey(sr => sr.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentRegistration>()
                .HasOne(sr => sr.Semester)
                .WithMany()
                .HasForeignKey(sr => sr.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RegistrationItem>()
                .HasOne(ri => ri.CourseOffering)
                .WithMany(co => co.RegistrationItems)
                .HasForeignKey(ri => ri.CourseOfferingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<WaitlistEntry>()
                .HasOne(w => w.Student)
                .WithMany()
                .HasForeignKey(w => w.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<WaitlistEntry>()
                .HasOne(w => w.CourseOffering)
                .WithMany(co => co.WaitlistEntries)
                .HasForeignKey(w => w.CourseOfferingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RegistrationHold>()
                .HasOne(rh => rh.Student)
                .WithMany(s => s.RegistrationHolds)
                .HasForeignKey(rh => rh.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RegistrationChangeRequest>()
                .HasOne(rc => rc.CourseOffering)
                .WithMany()
                .HasForeignKey(rc => rc.CourseOfferingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentAcademicRecord>()
                .HasOne(sar => sar.Student)
                .WithMany(s => s.AcademicRecords)
                .HasForeignKey(sar => sar.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<StudentAcademicRecord>()
                .HasOne(sar => sar.Course)
                .WithMany()
                .HasForeignKey(sar => sar.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentInvoice>()
                .HasOne(si => si.Student)
                .WithMany(s => s.Invoices)
                .HasForeignKey(si => si.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<AdmissionApplication>()
                .HasOne(a => a.ConvertedStudent)
                .WithMany()
                .HasForeignKey(a => a.ConvertedStudentId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
