using System;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    public class AttendanceRecord : BaseEntity
    {
        public int CourseOfferingId { get; set; }
        public CourseOffering? CourseOffering { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public DateTime ClassDate { get; set; } = DateTime.UtcNow.Date;
        public bool IsPresent { get; set; } = true;
        public string Remarks { get; set; } = string.Empty;
    }

    public class DocumentRequest : BaseEntity
    {
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public DocumentType DocumentType { get; set; } = DocumentType.BonafideCertificate;
        public string Purpose { get; set; } = "Scholarship / Official Verification";
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedDate { get; set; }
        public string AdminComments { get; set; } = string.Empty;
        public string CertificateNumber { get; set; } = string.Empty;
    }

    public class Announcement : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string TargetRole { get; set; } = "All"; // All, Student, Faculty, Advisor
        public string Category { get; set; } = "Academic"; // Academic, Event, Urgent, Exam
        public bool IsActive { get; set; } = true;
        public int Priority { get; set; } = 1;
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;
    }

    public class Notification : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = "Info"; // Info, Success, Warning, Danger
        public bool IsRead { get; set; } = false;
        public string ActionUrl { get; set; } = string.Empty;
    }

    public class AuditLog : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string IpAddress { get; set; } = "127.0.0.1";
    }
}
