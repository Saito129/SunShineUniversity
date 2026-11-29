using System;
using System.Collections.Generic;

namespace SunShineUniversity.Domain.Entities
{
    /// <summary>
    /// Faculty entity derived from Person.
    /// Demonstrates Inheritance, constructor chaining, and specialization.
    /// </summary>
    public class Faculty : Person
    {
        public string FacultyNumber { get; set; } = string.Empty; // e.g. SSU-FAC-101
        public string Designation { get; set; } = "Assistant Professor"; // Professor, Assoc Prof, Asst Prof, Lecturer
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string OfficeLocation { get; set; } = string.Empty;
        public DateTime HireDate { get; set; } = DateTime.UtcNow;

        // Navigation Collections
        public ICollection<CourseOffering> AssignedOfferings { get; set; } = new List<CourseOffering>();

        public Faculty() : base() { }

        public Faculty(string fullName, string email, string phoneNumber, string address, string facultyNumber, string designation, int departmentId)
            : base(fullName, email, phoneNumber, address)
        {
            FacultyNumber = facultyNumber;
            Designation = designation;
            DepartmentId = departmentId;
        }

        public override string GetDisplayTitle()
        {
            return $"{Designation} {FullName}";
        }

        public override string GetRoleSummary()
        {
            return $"{Designation} in {Department?.Name ?? "Department"}, specialized in {Specialization}. Office: {OfficeLocation}.";
        }

        public override string GetFormattedIdentifier()
        {
            return FacultyNumber;
        }
    }
}
