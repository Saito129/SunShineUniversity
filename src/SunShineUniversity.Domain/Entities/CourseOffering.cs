using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Common;

namespace SunShineUniversity.Domain.Entities
{
    public class CourseOffering : BaseEntity
    {
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public int? FacultyId { get; set; }
        public Faculty? Faculty { get; set; }

        public string SectionCode { get; set; } = "SEC-A";
        public int Capacity { get; set; } = 40;
        public int EnrolledCount { get; set; } = 0;
        public int WaitlistCapacity { get; set; } = 15;
        public int WaitlistCount { get; set; } = 0;

        public string Classroom { get; set; } = "Solaris Hall 301";
        public string Building { get; set; } = "Science Complex Ring A";

        public string ScheduleDays { get; set; } = "Mon,Wed,Fri"; // E.g. Mon,Wed,Fri
        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0); // 09:00
        public TimeSpan EndTime { get; set; } = new TimeSpan(10, 30, 0); // 10:30

        public string Syllabus { get; set; } = string.Empty;
        public bool IsOpenForRegistration { get; set; } = true;

        public ICollection<CourseSection> Sections { get; set; } = new List<CourseSection>();
        public ICollection<TimetableSlot> TimetableSlots { get; set; } = new List<TimetableSlot>();
        public ICollection<RegistrationItem> RegistrationItems { get; set; } = new List<RegistrationItem>();
        public ICollection<WaitlistEntry> WaitlistEntries { get; set; } = new List<WaitlistEntry>();

        public int AvailableSeats => Math.Max(0, Capacity - EnrolledCount);
        public bool IsFull => EnrolledCount >= Capacity;
    }

    public class CourseSection : BaseEntity
    {
        public int CourseOfferingId { get; set; }
        public CourseOffering? CourseOffering { get; set; }
        public string SectionName { get; set; } = "Section A1";
        public int Capacity { get; set; } = 25;
        public int EnrolledCount { get; set; } = 0;
        public string Classroom { get; set; } = "Room 102";
    }

    public class TimetableSlot : BaseEntity
    {
        public int CourseOfferingId { get; set; }
        public CourseOffering? CourseOffering { get; set; }
        public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Classroom { get; set; } = string.Empty;
        public string Building { get; set; } = string.Empty;
    }
}
