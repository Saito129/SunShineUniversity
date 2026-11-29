using System.Collections.Generic;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    public class Programme : BaseEntity
    {
        public string Code { get; set; } = string.Empty; // e.g. BSC-CS, BTECH-AI, MSC-DS
        public string Name { get; set; } = string.Empty; // Bachelor of Science in Computer Science
        public DegreeType DegreeType { get; set; } = DegreeType.Undergraduate;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int DurationYears { get; set; } = 4;
        public int TotalSemesters { get; set; } = 8;
        public int CreditRequirement { get; set; } = 120;
        public decimal MaxCreditsPerSemester { get; set; } = 18m;
        public decimal MinCreditsPerSemester { get; set; } = 12m;
        public string Description { get; set; } = string.Empty;
        public string EligibilityCriteria { get; set; } = string.Empty;
        public string CareerOpportunities { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();
    }
}
