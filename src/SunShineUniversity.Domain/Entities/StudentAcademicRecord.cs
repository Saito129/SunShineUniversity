using SunShineUniversity.Domain.Common;

namespace SunShineUniversity.Domain.Entities
{
    public class StudentAcademicRecord : BaseEntity
    {
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public int SemesterNumber { get; set; }
        public int CreditsEarned { get; set; } = 3;
        public decimal Marks { get; set; } = 85.0m;
        public string LetterGrade { get; set; } = "A";
        public decimal GradePoints { get; set; } = 4.0m; // 4.0 scale
        public bool IsPassed { get; set; } = true;
        public string Remarks { get; set; } = "Regular";
    }
}
