using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Common;

namespace SunShineUniversity.Domain.Entities
{
    public class AcademicYear : BaseEntity
    {
        public string YearName { get; set; } = "2026-2027";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; } = true;

        public ICollection<Semester> Semesters { get; set; } = new List<Semester>();
    }

    public class Semester : BaseEntity
    {
        public int AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public int SemesterNumber { get; set; } = 1; // 1 = Fall/Autumn, 2 = Spring, 3 = Summer
        public string Name { get; set; } = "Fall 2026";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; } = true;

        public ICollection<RegistrationPeriod> RegistrationPeriods { get; set; } = new List<RegistrationPeriod>();
        public ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();
    }

    public class RegistrationPeriod : BaseEntity
    {
        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }
        public string Name { get; set; } = "Fall 2026 Regular Registration";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime AddDropDeadline { get; set; }
        public DateTime WithdrawalDeadline { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
