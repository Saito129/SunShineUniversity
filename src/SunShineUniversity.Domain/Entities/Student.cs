using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    /// <summary>
    /// Student entity derived from Person.
    /// Demonstrates Inheritance, constructor chaining, and method overriding.
    /// </summary>
    public class Student : Person
    {
        public string StudentNumber { get; set; } = string.Empty; // e.g. SSU-2026-001
        public int ProgrammeId { get; set; }
        public Programme? Programme { get; set; }
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int CurrentSemester { get; set; } = 1;
        public int AdmissionYear { get; set; } = 2026;
        public StudentStatus StudentStatus { get; set; } = StudentStatus.Active;
        public decimal CGPA { get; set; } = 0.00m;
        public int EarnedCredits { get; set; } = 0;
        
        public int? AcademicAdvisorId { get; set; }
        public AcademicAdvisor? AcademicAdvisor { get; set; }

        public string GuardianName { get; set; } = string.Empty;
        public string GuardianPhone { get; set; } = string.Empty;
        public string EmergencyContact { get; set; } = string.Empty;

        // Navigation Collections
        public ICollection<StudentRegistration> Registrations { get; set; } = new List<StudentRegistration>();
        public ICollection<RegistrationHold> RegistrationHolds { get; set; } = new List<RegistrationHold>();
        public ICollection<StudentAcademicRecord> AcademicRecords { get; set; } = new List<StudentAcademicRecord>();
        public ICollection<StudentInvoice> Invoices { get; set; } = new List<StudentInvoice>();
        public ICollection<DocumentRequest> DocumentRequests { get; set; } = new List<DocumentRequest>();

        public Student() : base() { }

        public Student(string fullName, string email, string phoneNumber, string address, string studentNumber, int programmeId, int departmentId)
            : base(fullName, email, phoneNumber, address)
        {
            StudentNumber = studentNumber;
            ProgrammeId = programmeId;
            DepartmentId = departmentId;
        }

        public override string GetDisplayTitle()
        {
            return $"{FullName} (Student: {StudentNumber})";
        }

        public override string GetRoleSummary()
        {
            return $"Undergraduate/Postgraduate Student in {Programme?.Name ?? "Academic Programme"}, Semester {CurrentSemester}. Status: {StudentStatus}.";
        }

        public override string GetFormattedIdentifier()
        {
            return StudentNumber;
        }
    }
}
