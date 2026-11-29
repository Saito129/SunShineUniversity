using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    public class StudentRegistration : BaseEntity
    {
        public string ReferenceNumber { get; set; } = string.Empty; // e.g. SSU-REG-2026-F-00123
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public RegistrationStatus Status { get; set; } = RegistrationStatus.Draft;
        public int TotalCredits { get; set; } = 0;

        // Advisor Approval Section
        public int? AdvisorId { get; set; }
        public AcademicAdvisor? Advisor { get; set; }
        public ApprovalStatus AdvisorApprovalStatus { get; set; } = ApprovalStatus.Pending;
        public string AdvisorComments { get; set; } = string.Empty;
        public DateTime? AdvisorApprovalDate { get; set; }

        // Finalization & Student Declaration
        public bool IsFinalized { get; set; } = false;
        public DateTime? FinalizedDate { get; set; }
        public bool StudentDeclarationAccepted { get; set; } = false;
        public bool FinancialClearancePassed { get; set; } = true;

        public ICollection<RegistrationItem> Items { get; set; } = new List<RegistrationItem>();
        public ICollection<RegistrationChangeRequest> ChangeRequests { get; set; } = new List<RegistrationChangeRequest>();
    }

    public class RegistrationItem : BaseEntity
    {
        public int StudentRegistrationId { get; set; }
        public StudentRegistration? StudentRegistration { get; set; }

        public int CourseOfferingId { get; set; }
        public CourseOffering? CourseOffering { get; set; }

        public RegistrationItemStatus Status { get; set; } = RegistrationItemStatus.Registered;
        public decimal EarnedGradePoints { get; set; } = 0.0m;
        public string LetterGrade { get; set; } = string.Empty;
    }

    public class WaitlistEntry : BaseEntity
    {
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int CourseOfferingId { get; set; }
        public CourseOffering? CourseOffering { get; set; }

        public int Position { get; set; } = 1;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Waiting"; // Waiting, Offered, Accepted, Expired
        public DateTime? OfferedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class RegistrationHold : BaseEntity
    {
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public HoldType HoldType { get; set; } = HoldType.Financial;
        public string Reason { get; set; } = string.Empty;
        public string PlacedBy { get; set; } = string.Empty;
        public bool IsResolved { get; set; } = false;
        public DateTime? ResolvedAt { get; set; }
        public string ResolvedBy { get; set; } = string.Empty;
    }

    public class RegistrationChangeRequest : BaseEntity
    {
        public int StudentRegistrationId { get; set; }
        public StudentRegistration? StudentRegistration { get; set; }

        public ChangeType ChangeType { get; set; } = ChangeType.Add;
        public int CourseOfferingId { get; set; }
        public CourseOffering? CourseOffering { get; set; }

        public int? ReplacementCourseOfferingId { get; set; }
        public CourseOffering? ReplacementCourseOffering { get; set; }

        public string Reason { get; set; } = string.Empty;
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
        public string ReviewedBy { get; set; } = string.Empty;
        public string ReviewerComments { get; set; } = string.Empty;
        public DateTime? ReviewedAt { get; set; }
    }
}
