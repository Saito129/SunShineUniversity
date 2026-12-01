using System;
using Xunit;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Tests
{
    /// <summary>
    /// Comprehensive unit tests verifying the Object-Oriented Programming (OOP)
    /// concept of INHERITANCE:
    /// Base class: Person (abstract)
    /// Derived classes: Student, Faculty, AcademicAdvisor (derived from Faculty), Administrator.
    /// Demonstrates Liskov Substitution Principle (LSP) and Polymorphic method dispatch.
    /// </summary>
    public class InheritanceTests
    {
        [Fact]
        public void Student_InheritsFromPerson_AndImplementsPolymorphicMethods()
        {
            // Arrange
            Person student = new Student
            {
                FullName = "Shubham Sharma",
                StudentNumber = "SSU-2026-CS-001",
                Email = "shubham.sharma@sunshine.edu",
                CGPA = 3.85m,
                EarnedCredits = 45,
                StudentStatus = StudentStatus.Active
            };

            // Act
            string displayTitle = student.GetDisplayTitle();
            string roleSummary = student.GetRoleSummary();
            string identifier = student.GetFormattedIdentifier();

            // Assert
            Assert.Equal("Shubham Sharma (Student: SSU-2026-CS-001)", displayTitle);
            Assert.Contains("Active", roleSummary);
            Assert.Contains("Semester 1", roleSummary);
            Assert.True(student is Student);
            Assert.Equal(3.85m, ((Student)student).CGPA);
            Assert.Equal(45, ((Student)student).EarnedCredits);
            Assert.Equal("SSU-2026-CS-001", identifier);
            Assert.True(student is Person);
        }

        [Fact]
        public void Faculty_InheritsFromPerson_AndFormatsDesignationProperly()
        {
            // Arrange
            Person faculty = new Faculty
            {
                FullName = "Grace Hopper",
                FacultyNumber = "FAC-CS-002",
                Designation = "Professor & Research Chair",
                OfficeLocation = "Alan Turing Hall, Suite 305",
                Specialization = "Compilers and Programming Systems",
                Email = "grace.hopper@sunshine.edu"
            };

            // Act
            string displayTitle = faculty.GetDisplayTitle();
            string roleSummary = faculty.GetRoleSummary();
            string identifier = faculty.GetFormattedIdentifier();

            // Assert
            Assert.Equal("Professor & Research Chair Grace Hopper", displayTitle);
            Assert.Contains("Alan Turing Hall, Suite 305", roleSummary);
            Assert.Contains("Compilers and Programming Systems", roleSummary);
            Assert.Equal("FAC-CS-002", identifier);
            Assert.True(faculty is Person);
            Assert.True(faculty is Faculty);
        }

        [Fact]
        public void AcademicAdvisor_MultiLevelInheritance_InheritsFromFacultyWhichInheritsFromPerson()
        {
            // Arrange: AcademicAdvisor inherits from Faculty -> Person
            AcademicAdvisor advisor = new AcademicAdvisor
            {
                FullName = "Alan Turing",
                FacultyNumber = "FAC-CS-001",
                AdvisorNumber = "ADV-CS-001",
                Designation = "Senior Associate Professor",
                OfficeLocation = "Turing Hall 401",
                MaxStudentCapacity = 50,
                AssignedDepartmentId = 1,
                OfficeHours = "Mon-Thu 2:00 PM - 4:00 PM"
            };

            // Act
            Person asPerson = advisor;
            Faculty asFaculty = advisor;
            string displayTitle = asPerson.GetDisplayTitle();
            string roleSummary = asPerson.GetRoleSummary();
            string identifier = asPerson.GetFormattedIdentifier();

            // Assert
            Assert.True(advisor is Faculty, "AcademicAdvisor must inherit from Faculty");
            Assert.True(advisor is Person, "AcademicAdvisor must indirectly inherit from Person");
            Assert.Equal("Academic Advisor: Senior Associate Professor Alan Turing", displayTitle);
            Assert.Contains("Department 1", roleSummary);
            Assert.Contains("Mon-Thu 2:00 PM - 4:00 PM", roleSummary);
            Assert.Equal("ADV-CS-001", identifier);
            Assert.Equal("Turing Hall 401", asFaculty.OfficeLocation);
            Assert.Equal(50, advisor.MaxStudentCapacity);
        }

        [Fact]
        public void Administrator_InheritsFromPerson_AndReflectsAdministrativeAuthority()
        {
            // Arrange
            Person admin = new Administrator
            {
                FullName = "Victoria Sterling",
                EmployeeNumber = "ADM-EXEC-001",
                AdminLevel = "University Registrar",
                AdministrativeDepartment = "Office of Academic Records"
            };

            // Act
            string displayTitle = admin.GetDisplayTitle();
            string roleSummary = admin.GetRoleSummary();
            string identifier = admin.GetFormattedIdentifier();

            // Assert
            Assert.Equal("University Registrar - Victoria Sterling", displayTitle);
            Assert.Contains("Office of Academic Records", roleSummary);
            Assert.Contains("ADM-EXEC-001", roleSummary);
            Assert.Equal("ADM-EXEC-001", identifier);
            Assert.True(admin is Person);
            Assert.True(admin is Administrator);
        }

        [Fact]
        public void PolymorphicCollection_DispatchesCorrectImplementationAtRuntime()
        {
            // Arrange: Collection of abstract Person references pointing to distinct derived entities
            Person[] personnel = new Person[]
            {
                new Student { FullName = "John Doe", StudentNumber = "SSU-100" },
                new Faculty { FullName = "Ada Lovelace", Designation = "Dr.", FacultyNumber = "FAC-1" },
                new AcademicAdvisor { FullName = "Claude Shannon", Designation = "Prof.", AdvisorNumber = "ADV-1" },
                new Administrator { FullName = "Margaret Hamilton", AdminLevel = "Director of IT", EmployeeNumber = "ADM-1" }
            };

            // Act & Assert
            Assert.Equal("John Doe (Student: SSU-100)", personnel[0].GetDisplayTitle());
            Assert.Equal("Dr. Ada Lovelace", personnel[1].GetDisplayTitle());
            Assert.Equal("Academic Advisor: Prof. Claude Shannon", personnel[2].GetDisplayTitle());
            Assert.Equal("Director of IT - Margaret Hamilton", personnel[3].GetDisplayTitle());
        }
    }
}
