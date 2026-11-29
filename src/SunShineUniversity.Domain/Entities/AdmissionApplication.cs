using System;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    public class AdmissionApplication : BaseEntity
    {
        public string ApplicationNumber { get; set; } = string.Empty; // e.g. SSU-APP-2026-0001
        
        // Personal Details
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Nationality { get; set; } = "Indian";
        public string Address { get; set; } = string.Empty;

        // Academic Background
        public string PreviousQualification { get; set; } = "Higher Secondary / 12th Grade";
        public string PreviousInstitution { get; set; } = string.Empty;
        public string BoardOrUniversity { get; set; } = string.Empty;
        public int PassingYear { get; set; } = 2026;
        public decimal MarksOrCGPA { get; set; }
        public string EntranceExamDetails { get; set; } = string.Empty;

        // Programme Applied For
        public int ProgrammeId { get; set; }
        public Programme? Programme { get; set; }
        public string PreferredIntake { get; set; } = "Fall 2026";

        // Status & Administration
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;
        public string AdminReviewRemarks { get; set; } = string.Empty;
        public DateTime? DecisionDate { get; set; }
        public string ReviewedBy { get; set; } = string.Empty;

        // Document paths
        public string PhotoUrl { get; set; } = string.Empty;
        public string TranscriptDocumentUrl { get; set; } = string.Empty;
        public string IdentityDocumentUrl { get; set; } = string.Empty;

        // Converted Student Id if accepted
        public int? ConvertedStudentId { get; set; }
        public Student? ConvertedStudent { get; set; }
    }
}
