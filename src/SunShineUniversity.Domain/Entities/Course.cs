using System.Collections.Generic;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Code { get; set; } = string.Empty; // e.g. CS101, CS204
        public string Title { get; set; } = string.Empty; // Data Structures and Algorithms
        public string Description { get; set; } = string.Empty;
        public int Credits { get; set; } = 3;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int TargetSemester { get; set; } = 1;
        public CourseCategory Category { get; set; } = CourseCategory.Core;
        public CourseType Type { get; set; } = CourseType.Lecture;
        public bool IsActive { get; set; } = true;

        // Prerequisites: courses that must be passed before registering for this course
        public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>();
        public ICollection<CourseOffering> Offerings { get; set; } = new List<CourseOffering>();
    }

    public class CoursePrerequisite : BaseEntity
    {
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public int PrerequisiteCourseId { get; set; }
        public Course? PrerequisiteCourse { get; set; }

        public decimal MinimumGradeRequired { get; set; } = 2.0m; // C or 2.0 GPA minimum
    }
}
