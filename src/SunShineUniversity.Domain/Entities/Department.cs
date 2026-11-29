using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using SunShineUniversity.Domain.Common;

namespace SunShineUniversity.Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Code { get; set; } = string.Empty; // e.g. CS, EE, ME, BIZ
        public string Name { get; set; } = string.Empty; // Department of Computer Science & Engineering
        public string Description { get; set; } = string.Empty;
        public string CoordinatorName { get; set; } = string.Empty;
        public string CoordinatorEmail { get; set; } = string.Empty;
        public string Building { get; set; } = "Sun Shine Academic Complex";
        
        [NotMapped]
        public string ImagePath { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public string GetDisplayImage()
        {
            if (!string.IsNullOrEmpty(ImagePath)) return ImagePath;
            return Code?.ToUpperInvariant() switch
            {
                "ENG" or "ME" => "/images/dept-engineering.png",
                "TECH" or "CSE" => "/images/dept-technology.png",
                "AERO" => "/images/dept-aerospace.png",
                "MED" => "/images/dept-medical.png",
                "NANO" => "/images/dept-nanosciences.png",
                "HUM" => "/images/dept-humanities.png",
                _ => "/images/dept-technology.png"
            };
        }

        public ICollection<Programme> Programmes { get; set; } = new List<Programme>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Faculty> FacultyMembers { get; set; } = new List<Faculty>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
