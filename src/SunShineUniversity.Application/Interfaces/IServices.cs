using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SunShineUniversity.Application.DTOs;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Domain.Rules;

namespace SunShineUniversity.Application.Interfaces
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllCoursesAsync(string? search = null, int? departmentId = null, int? semester = null, CourseCategory? category = null);
        Task<Course?> GetCourseByIdAsync(int id);
        Task<List<CourseOffering>> GetActiveOfferingsAsync(int semesterId, string? search = null, int? departmentId = null);
        Task<CourseOffering?> GetOfferingByIdAsync(int id);
        Task<bool> CreateCourseAsync(Course course);
        Task<bool> UpdateCourseAsync(Course course);
        Task<bool> CreateOfferingAsync(CourseOffering offering);
    }

    public interface IRegistrationService
    {
        Task<RegistrationValidationSummary> ValidateCourseSelectionAsync(int studentId, int semesterId, List<int> courseOfferingIds);
        Task<StudentRegistration> SubmitPreRegistrationAsync(int studentId, int semesterId, List<int> courseOfferingIds);
        Task<StudentRegistration?> GetCurrentRegistrationAsync(int studentId, int semesterId);
        Task<StudentRegistration?> GetRegistrationByIdAsync(int id);
        Task<bool> FinalizeRegistrationAsync(int registrationId, bool declarationAccepted);
        Task<bool> RequestAddDropAsync(int registrationId, ChangeType type, int offeringId, int? replacementOfferingId, string reason);
        Task<bool> ProcessAddDropRequestAsync(int changeRequestId, bool isApproved, string reviewerComments, string reviewerName);
        Task<WaitlistEntry> JoinWaitlistAsync(int studentId, int offeringId);
        Task<List<WaitlistEntry>> GetStudentWaitlistAsync(int studentId);
    }

    public interface IStudentService
    {
        Task<Student?> GetStudentByUserIdAsync(string userId);
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> GetStudentByStudentNumberAsync(string studentNumber);
        Task<List<Student>> GetAllStudentsAsync(int? programmeId = null, int? departmentId = null, string? search = null);
        Task<List<StudentAcademicRecord>> GetAcademicRecordsAsync(int studentId);
        Task<List<RegistrationHold>> GetStudentHoldsAsync(int studentId);
        Task<bool> RequestDocumentAsync(int studentId, DocumentType type, string purpose);
        Task<List<DocumentRequest>> GetStudentDocumentRequestsAsync(int studentId);
        Task<bool> UpdateProfileAsync(int studentId, string phone, string address, string guardianName, string guardianPhone);
        Task<bool> UpdateLoginEmailAsync(int studentId, string newEmail);
        Task<bool> LinkUserAccountAsync(int studentId, string userId, string? emailOverride = null);
        Task<bool> UpdateStudentStatusAsync(int studentId, StudentStatus status);
        Task<bool> RemoveStudentAsync(int studentId);
    }

    public interface IFacultyService
    {
        Task<Faculty?> GetFacultyByUserIdAsync(string userId);
        Task<Faculty?> GetFacultyByIdAsync(int id);
        Task<List<Faculty>> GetAllFacultyAsync(int? departmentId = null);
        Task<List<CourseOffering>> GetFacultyAssignedOfferingsAsync(int facultyId, int? semesterId = null);
        Task<List<Student>> GetCourseOfferingRosterAsync(int offeringId);
        Task<bool> RecordAttendanceAsync(int offeringId, DateTime date, List<(int StudentId, bool IsPresent, string Remarks)> attendanceList);
        Task<List<AttendanceRecord>> GetAttendanceHistoryAsync(int offeringId, DateTime? date = null);
    }

    public interface IAcademicAdvisorService
    {
        Task<AcademicAdvisor?> GetAdvisorByUserIdAsync(string userId);
        Task<AcademicAdvisor?> GetAdvisorByIdAsync(int id);
        Task<List<AcademicAdvisor>> GetAllAdvisorsAsync();
        Task<List<Student>> GetAssignedStudentsAsync(int advisorId);
        Task<List<StudentRegistration>> GetPendingRegistrationsAsync(int advisorId);
        Task<bool> ReviewRegistrationAsync(int registrationId, int advisorId, ApprovalStatus decision, string comments);
        Task<StudentRegistration?> GetRegistrationForReviewAsync(int registrationId);
    }

    public interface IFinanceService
    {
        Task<List<StudentInvoice>> GetStudentInvoicesAsync(int studentId);
        Task<StudentInvoice?> GetInvoiceByIdAsync(int invoiceId);
        Task<PaymentRecord> ProcessSandboxPaymentAsync(int invoiceId, decimal amount, string paymentMethod);
        Task<bool> HasFinancialHoldAsync(int studentId);
        Task<bool> PlaceFinancialHoldAsync(int studentId, string reason, string placedBy);
        Task<bool> ReleaseHoldAsync(int holdId, string resolvedBy);
        Task<List<StudentInvoice>> GetAllInvoicesAsync(InvoiceStatus? status = null);
        Task<List<FeeStructure>> GetFeeStructuresAsync();
    }

    public interface INotificationService
    {
        Task SendNotificationAsync(string userId, string title, string message, string type = "Info", string actionUrl = "");
        Task<List<Notification>> GetUserNotificationsAsync(string userId);
        Task MarkAsReadAsync(int notificationId);
        Task<List<Announcement>> GetActiveAnnouncementsAsync(string role = "All");
        Task<bool> CreateAnnouncementAsync(Announcement announcement);
    }

    public interface IReportService
    {
        Task<AdminDashboardMetricsDto> GetAdminMetricsAsync();
        Task<StudentDashboardMetricsDto> GetStudentMetricsAsync(int studentId, int semesterId);
        Task<FacultyDashboardMetricsDto> GetFacultyMetricsAsync(int facultyId, int semesterId);
        Task<AdvisorDashboardMetricsDto> GetAdvisorMetricsAsync(int advisorId);
    }

    public interface IAdmissionService
    {
        Task<AdmissionApplication> SubmitApplicationAsync(AdmissionApplication application);
        Task<AdmissionApplication?> GetApplicationByNumberAsync(string appNumber);
        Task<List<AdmissionApplication>> GetAllApplicationsAsync(ApplicationStatus? status = null);
        Task<bool> ReviewApplicationAsync(int applicationId, ApplicationStatus status, string remarks, string reviewedBy);
        Task<Student> ConvertApplicantToStudentAsync(int applicationId);
    }

    public interface IRegistrationRuleEngine
    {
        Task<RegistrationValidationSummary> EvaluateRulesAsync(RegistrationContext context);
    }
}
