using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Domain.Rules;

namespace SunShineUniversity.Application.DTOs
{
    public class RegistrationValidationSummary
    {
        public bool IsValid => Results.All(r => r.IsValid);
        public List<RuleValidationResult> Results { get; set; } = new();
        public List<string> Errors => Results.Where(r => !r.IsValid).Select(r => r.Message).ToList();
        public int TotalCreditsCalculated { get; set; }
    }

    public class AdminDashboardMetricsDto
    {
        public int TotalStudents { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalProgrammes { get; set; }
        public int TotalCourses { get; set; }
        public int TotalActiveRegistrations { get; set; }
        public int PendingAdvisorApprovals { get; set; }
        public int TotalApplicants { get; set; }
        public decimal TotalFeeCollected { get; set; }
        public decimal OutstandingFeeBalance { get; set; }

        public List<string> DepartmentLabels { get; set; } = new();
        public List<int> DepartmentStudentCounts { get; set; } = new();
        public List<string> RegistrationStatusLabels { get; set; } = new();
        public List<int> RegistrationStatusCounts { get; set; } = new();
    }

    public class StudentDashboardMetricsDto
    {
        public Student Student { get; set; } = null!;
        public Semester CurrentSemester { get; set; } = null!;
        public StudentRegistration? CurrentRegistration { get; set; }
        public int RegisteredCoursesCount { get; set; }
        public int RegisteredCredits { get; set; }
        public decimal OutstandingBalance { get; set; }
        public int ActiveHoldsCount { get; set; }
        public List<RegistrationHold> ActiveHolds { get; set; } = new();
        public List<Announcement> Announcements { get; set; } = new();
        public List<CourseOffering> EnrolledOfferings { get; set; } = new();
    }

    public class FacultyDashboardMetricsDto
    {
        public Faculty Faculty { get; set; } = null!;
        public List<CourseOffering> AssignedOfferings { get; set; } = new();
        public int TotalEnrolledStudents { get; set; }
        public int PendingRequestsCount { get; set; }
        public List<Announcement> Announcements { get; set; } = new();
    }

    public class AdvisorDashboardMetricsDto
    {
        public AcademicAdvisor Advisor { get; set; } = null!;
        public int TotalAdvisedStudents { get; set; }
        public int PendingApprovalsCount { get; set; }
        public List<StudentRegistration> PendingRegistrations { get; set; } = new();
        public List<Student> AdvisedStudents { get; set; } = new();
    }
}
