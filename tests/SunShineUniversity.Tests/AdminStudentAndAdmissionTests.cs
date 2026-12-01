using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Services;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Infrastructure.Data;
using Xunit;

namespace SunShineUniversity.Tests
{
    public class AdminStudentAndAdmissionTests
    {
        private const string ConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=SunShineUniversityDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

        private static ApplicationDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task RemoveStudentAsync_RemovesStudentAndDependentRecords_InsideSqlServer()
        {
            using var context = CreateDbContext();
            await using var transaction = await context.Database.BeginTransactionAsync();

            var programme = await context.Programmes.FirstAsync();
            var semester = await context.Semesters.FirstAsync();
            var offering = await context.CourseOfferings.FirstAsync();
            var course = await context.Courses.FirstAsync();
            int initialEnrolledCount = offering.EnrolledCount;

            var student = new Student
            {
                FullName = "Temp Test Student",
                Email = "temp.remove.test@sunshine.edu",
                StudentNumber = "SSU-TEST-REM-001",
                ProgrammeId = programme.Id,
                DepartmentId = programme.DepartmentId,
                UserId = "test-user-remove-001",
                StudentStatus = StudentStatus.Active
            };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            var application = new AdmissionApplication
            {
                ApplicationNumber = "SSU-APP-TEST-001",
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = DateTime.UtcNow.AddYears(-19),
                ProgrammeId = programme.Id,
                Status = ApplicationStatus.Accepted,
                ConvertedStudentId = student.Id
            };
            context.AdmissionApplications.Add(application);

            offering.EnrolledCount = initialEnrolledCount + 1;
            var registration = new StudentRegistration
            {
                ReferenceNumber = "SSU-REG-TEST-001",
                StudentId = student.Id,
                SemesterId = semester.Id,
                IsFinalized = true,
                Status = RegistrationStatus.Confirmed
            };
            registration.Items.Add(new RegistrationItem
            {
                CourseOfferingId = offering.Id,
                Status = RegistrationItemStatus.Registered
            });
            context.StudentRegistrations.Add(registration);

            context.RegistrationHolds.Add(new RegistrationHold
            {
                StudentId = student.Id,
                HoldType = HoldType.Academic,
                Reason = "Test hold"
            });

            context.StudentAcademicRecords.Add(new StudentAcademicRecord
            {
                StudentId = student.Id,
                CourseId = course.Id,
                SemesterId = semester.Id,
                SemesterNumber = 1,
                CreditsEarned = 3,
                Marks = 80m,
                LetterGrade = "A",
                GradePoints = 3.7m,
                IsPassed = true
            });

            var invoice = new StudentInvoice
            {
                StudentId = student.Id,
                SemesterId = semester.Id,
                InvoiceNumber = "SSU-INV-TEST-001",
                TotalAmount = 5000m,
                PaidAmount = 5000m,
                DueDate = DateTime.UtcNow.AddDays(30),
                Status = InvoiceStatus.Paid
            };
            invoice.Payments.Add(new PaymentRecord
            {
                TransactionReference = "TXN-TEST-001",
                Amount = 5000m,
                Status = PaymentStatus.Successful
            });
            context.StudentInvoices.Add(invoice);

            context.WaitlistEntries.Add(new WaitlistEntry
            {
                StudentId = student.Id,
                CourseOfferingId = offering.Id
            });

            context.AttendanceRecords.Add(new AttendanceRecord
            {
                StudentId = student.Id,
                CourseOfferingId = offering.Id,
                IsPresent = true
            });

            context.DocumentRequests.Add(new DocumentRequest
            {
                StudentId = student.Id,
                DocumentType = DocumentType.BonafideCertificate
            });

            context.Notifications.Add(new Notification
            {
                UserId = student.UserId,
                Title = "Welcome",
                Message = "Test notification"
            });

            await context.SaveChangesAsync();

            var service = new StudentService(context);

            // Act
            bool removed = await service.RemoveStudentAsync(student.Id);

            // Assert
            Assert.True(removed);
            Assert.Null(await context.Students.FindAsync(student.Id));
            Assert.Empty(await context.StudentRegistrations.Where(r => r.StudentId == student.Id).ToListAsync());
            Assert.Empty(await context.RegistrationHolds.Where(h => h.StudentId == student.Id).ToListAsync());
            Assert.Empty(await context.StudentInvoices.Where(i => i.StudentId == student.Id).ToListAsync());
            Assert.Empty(await context.Notifications.Where(n => n.UserId == student.UserId).ToListAsync());

            var updatedApp = await context.AdmissionApplications.FindAsync(application.Id);
            Assert.NotNull(updatedApp);
            Assert.Null(updatedApp!.ConvertedStudentId);
            Assert.Equal(ApplicationStatus.Withdrawn, updatedApp.Status);

            var updatedOffering = await context.CourseOfferings.FindAsync(offering.Id);
            Assert.Equal(initialEnrolledCount, updatedOffering!.EnrolledCount);

            await transaction.RollbackAsync();
        }

        [Fact]
        public async Task ReviewApplicationAsync_RejectsPendingApplication_AndBlocksSubsequentConversion()
        {
            using var context = CreateDbContext();
            await using var transaction = await context.Database.BeginTransactionAsync();

            var programme = await context.Programmes.FirstAsync();
            var application = new AdmissionApplication
            {
                ApplicationNumber = "SSU-APP-TEST-REJ",
                FullName = "Test Applicant",
                Email = "applicant.reject@sunshine.edu",
                DateOfBirth = DateTime.UtcNow.AddYears(-19),
                ProgrammeId = programme.Id,
                Status = ApplicationStatus.Submitted
            };
            context.AdmissionApplications.Add(application);
            await context.SaveChangesAsync();

            var service = new AdmissionService(context);

            // Act
            bool rejected = await service.ReviewApplicationAsync(
                application.Id,
                ApplicationStatus.Rejected,
                "Minimum eligibility score not met.",
                "System Administrator");

            // Assert
            Assert.True(rejected);
            var stored = await context.AdmissionApplications.FindAsync(application.Id);
            Assert.NotNull(stored);
            Assert.Equal(ApplicationStatus.Rejected, stored!.Status);
            Assert.Equal("Minimum eligibility score not met.", stored.AdminReviewRemarks);
            Assert.Equal("System Administrator", stored.ReviewedBy);
            Assert.NotNull(stored.DecisionDate);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ConvertApplicantToStudentAsync(application.Id));

            await transaction.RollbackAsync();
        }

        [Fact]
        public async Task ConvertApplicant_And_StudentCredentialLinkAndEmailUpdate_PersistCleanly()
        {
            using var context = CreateDbContext();
            await using var transaction = await context.Database.BeginTransactionAsync();

            var programme = await context.Programmes.FirstAsync();
            var application = new AdmissionApplication
            {
                ApplicationNumber = "SSU-APP-TEST-CRED",
                FullName = "Kiran Patel",
                Email = "kiran.patel@example.com",
                DateOfBirth = DateTime.UtcNow.AddYears(-19),
                ProgrammeId = programme.Id,
                Status = ApplicationStatus.Submitted
            };
            context.AdmissionApplications.Add(application);
            await context.SaveChangesAsync();

            var admissionService = new AdmissionService(context);
            var studentService = new StudentService(context);

            var student = await admissionService.ConvertApplicantToStudentAsync(application.Id);
            Assert.False(string.IsNullOrWhiteSpace(student.StudentNumber));
            Assert.StartsWith($"SSU-{DateTime.UtcNow.Year}-", student.StudentNumber);

            bool linked = await studentService.LinkUserAccountAsync(student.Id, "identity-user-123", "kiran.patel@sunshine.edu");
            Assert.True(linked);

            bool emailUpdated = await studentService.UpdateLoginEmailAsync(student.Id, "kiran.updated@sunshine.edu");
            Assert.True(emailUpdated);

            var reloaded = await studentService.GetStudentByStudentNumberAsync(student.StudentNumber);
            Assert.NotNull(reloaded);
            Assert.Equal("identity-user-123", reloaded!.UserId);
            Assert.Equal("kiran.updated@sunshine.edu", reloaded.Email);

            await transaction.RollbackAsync();
        }
    }
}
