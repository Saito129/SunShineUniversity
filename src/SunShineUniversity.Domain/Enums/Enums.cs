namespace SunShineUniversity.Domain.Enums
{
    public enum StudentStatus
    {
        Active = 1,
        Probation = 2,
        Suspended = 3,
        Graduated = 4,
        Withdrawn = 5
    }

    public enum ApplicationStatus
    {
        Draft = 1,
        Submitted = 2,
        UnderReview = 3,
        DocumentsRequired = 4,
        Shortlisted = 5,
        Accepted = 6,
        Rejected = 7,
        Withdrawn = 8
    }

    public enum RegistrationStatus
    {
        Draft = 1,
        SubmittedForApproval = 2,
        ApprovedByAdvisor = 3,
        RejectedByAdvisor = 4,
        ChangesRequested = 5,
        Confirmed = 6,
        Cancelled = 7
    }

    public enum ApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        ModificationRequested = 4
    }

    public enum RegistrationItemStatus
    {
        Registered = 1,
        Dropped = 2,
        Withdrawn = 3
    }

    public enum HoldType
    {
        Academic = 1,
        Financial = 2,
        Disciplinary = 3,
        Document = 4
    }

    public enum ChangeType
    {
        Add = 1,
        Drop = 2,
        Withdraw = 3,
        Replace = 4
    }

    public enum DegreeType
    {
        Undergraduate = 1,
        Postgraduate = 2,
        Doctoral = 3,
        Diploma = 4
    }

    public enum CourseCategory
    {
        Core = 1,
        Elective = 2,
        UniversityRequired = 3,
        GeneralEducation = 4,
        Lab = 5
    }

    public enum CourseType
    {
        Lecture = 1,
        Practical = 2,
        Seminar = 3,
        Project = 4
    }

    public enum DocumentType
    {
        BonafideCertificate = 1,
        StatusCertificate = 2,
        OfficialTranscript = 3,
        FeeReceipt = 4,
        CharacterCertificate = 5
    }

    public enum InvoiceStatus
    {
        Unpaid = 1,
        PartiallyPaid = 2,
        Paid = 3,
        Overdue = 4,
        Waived = 5
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Successful = 2,
        Failed = 3
    }
}
