using System.Collections.Generic;

namespace SunShineUniversity.Domain.Entities
{
    /// <summary>
    /// Academic Advisor entity derived from Faculty.
    /// Demonstrates Multi-level Inheritance: AcademicAdvisor -> Faculty -> Person -> BaseEntity.
    /// </summary>
    public class AcademicAdvisor : Faculty
    {
        public string AdvisorNumber { get; set; } = string.Empty; // e.g. SSU-ADV-01
        public int AssignedDepartmentId { get; set; }
        public int MaxStudentCapacity { get; set; } = 40;
        public string OfficeHours { get; set; } = "Mon-Thu 2:00 PM - 4:00 PM";

        // Navigation Collections
        public ICollection<Student> AdvisedStudents { get; set; } = new List<Student>();
        public ICollection<StudentRegistration> ApprovedRegistrations { get; set; } = new List<StudentRegistration>();

        public AcademicAdvisor() : base() { }

        public AcademicAdvisor(string fullName, string email, string phoneNumber, string address, string facultyNumber, string designation, int departmentId, string advisorNumber)
            : base(fullName, email, phoneNumber, address, facultyNumber, designation, departmentId)
        {
            AdvisorNumber = advisorNumber;
            AssignedDepartmentId = departmentId;
        }

        public override string GetDisplayTitle()
        {
            return $"Academic Advisor: {Designation} {FullName}";
        }

        public override string GetRoleSummary()
        {
            return $"Academic Advisor for Department {AssignedDepartmentId}. Office Hours: {OfficeHours}. Assigned Students: {AdvisedStudents.Count}/{MaxStudentCapacity}.";
        }

        public override string GetFormattedIdentifier()
        {
            return AdvisorNumber;
        }
    }
}
