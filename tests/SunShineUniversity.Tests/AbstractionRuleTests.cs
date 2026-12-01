using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Domain.Rules;

namespace SunShineUniversity.Tests
{
    /// <summary>
    /// Comprehensive unit tests verifying the Object-Oriented Programming (OOP)
    /// concept of ABSTRACTION & POLYMORPHISM:
    /// Base class: RegistrationRule (abstract)
    /// Concrete implementations:
    /// - CreditLimitRule
    /// - PrerequisiteRule
    /// - ScheduleConflictRule
    /// - CourseCapacityRule
    /// - RegistrationHoldRule
    /// - RegistrationPeriodRule
    /// </summary>
    public class AbstractionRuleTests
    {
        [Fact]
        public async Task CreditLimitRule_Passes_WhenCreditsWithinBoundaries()
        {
            // Arrange
            var rule = new CreditLimitRule();
            var context = new RegistrationContext
            {
                Student = new Student { Id = 1, FullName = "Shubham Sharma" },
                MinAllowedCredits = 12,
                MaxAllowedCredits = 21,
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 1, Course = new Course { Code = "CS101", Credits = 4 } },
                    new CourseOffering { Id = 2, Course = new Course { Code = "CS102", Credits = 4 } },
                    new CourseOffering { Id = 3, Course = new Course { Code = "MAT101", Credits = 4 } },
                    new CourseOffering { Id = 4, Course = new Course { Code = "ENG101", Credits = 3 } }
                } // Total = 15 credits (between 12 and 21)
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.True(result.IsValid);
            Assert.Contains("Validation passed", result.Message);
            Assert.Equal("Credit Limit Validation Rule", rule.RuleName);
        }

        [Fact]
        public async Task CreditLimitRule_Fails_WhenCreditsExceedMaximum()
        {
            // Arrange
            var rule = new CreditLimitRule();
            var context = new RegistrationContext
            {
                Student = new Student { Id = 1, FullName = "Shubham Sharma" },
                MinAllowedCredits = 12,
                MaxAllowedCredits = 16,
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 1, Course = new Course { Code = "CS101", Credits = 4 } },
                    new CourseOffering { Id = 2, Course = new Course { Code = "CS102", Credits = 4 } },
                    new CourseOffering { Id = 3, Course = new Course { Code = "CS201", Credits = 4 } },
                    new CourseOffering { Id = 4, Course = new Course { Code = "CS202", Credits = 4 } },
                    new CourseOffering { Id = 5, Course = new Course { Code = "MAT101", Credits = 4 } }
                } // Total = 20 credits (> 16)
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("CREDIT_LIMIT_EXCEEDED", result.ErrorCode);
            Assert.Contains("exceeds maximum allowed limit of 16 credits", result.Message);
        }

        [Fact]
        public async Task PrerequisiteRule_Fails_WhenRequiredPrerequisiteNotCompleted()
        {
            // Arrange
            var rule = new PrerequisiteRule();
            var prereqCourse = new Course { Id = 10, Code = "CS101", Title = "Intro to Programming" };
            var advancedCourse = new Course
            {
                Id = 20,
                Code = "CS201",
                Title = "Data Structures & Algorithms",
                Prerequisites = new List<CoursePrerequisite>
                {
                    new CoursePrerequisite { PrerequisiteCourseId = 10, PrerequisiteCourse = prereqCourse, MinimumGradeRequired = 2.0m }
                }
            };

            var context = new RegistrationContext
            {
                Student = new Student { Id = 1, FullName = "Shubham Sharma" },
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 100, CourseId = 20, Course = advancedCourse }
                },
                PassedCoursesHistory = new List<StudentAcademicRecord>() // Empty academic record
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("PREREQUISITE_MISSING", result.ErrorCode);
            Assert.Contains("CS101", result.Message);
            Assert.Contains("CS201", result.Message);
        }

        [Fact]
        public async Task PrerequisiteRule_Passes_WhenRequiredPrerequisiteIsCompleted()
        {
            // Arrange
            var rule = new PrerequisiteRule();
            var prereqCourse = new Course { Id = 10, Code = "CS101", Title = "Intro to Programming" };
            var advancedCourse = new Course
            {
                Id = 20,
                Code = "CS201",
                Title = "Data Structures & Algorithms",
                Prerequisites = new List<CoursePrerequisite>
                {
                    new CoursePrerequisite { PrerequisiteCourseId = 10, PrerequisiteCourse = prereqCourse, MinimumGradeRequired = 2.0m }
                }
            };

            var context = new RegistrationContext
            {
                Student = new Student { Id = 1, FullName = "Shubham Sharma" },
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 100, CourseId = 20, Course = advancedCourse }
                },
                PassedCoursesHistory = new List<StudentAcademicRecord>
                {
                    new StudentAcademicRecord
                    {
                        StudentId = 1,
                        CourseId = 10,
                        LetterGrade = "A",
                        IsPassed = true
                    }
                }
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.True(result.IsValid);
            Assert.Equal("Validation passed.", result.Message);
        }

        [Fact]
        public async Task ScheduleConflictRule_DetectsOverlappingTimetableSlots()
        {
            // Arrange
            var rule = new ScheduleConflictRule();
            var offeringA = new CourseOffering
            {
                Id = 1,
                Course = new Course { Code = "CS101" },
                ScheduleDays = "Monday, Wednesday",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 30, 0)
            };
            var offeringB = new CourseOffering
            {
                Id = 2,
                Course = new Course { Code = "MAT101" },
                ScheduleDays = "Monday, Friday", // Monday overlaps!
                StartTime = new TimeSpan(10, 0, 0), // Overlaps with 9:00 - 10:30!
                EndTime = new TimeSpan(11, 30, 0)
            };

            var context = new RegistrationContext
            {
                Student = new Student { Id = 1 },
                SelectedOfferings = new List<CourseOffering> { offeringA, offeringB }
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("TIMETABLE_OVERLAP", result.ErrorCode);
            Assert.Contains("Schedule conflict detected on [Monday]", result.Message);
        }

        [Fact]
        public async Task CourseCapacityRule_Fails_WhenOfferingIsFull()
        {
            // Arrange
            var rule = new CourseCapacityRule();
            var fullOffering = new CourseOffering
            {
                Id = 5,
                Course = new Course { Code = "CS301", Title = "Cloud Architecture" },
                Capacity = 30,
                EnrolledCount = 30 // Full!
            };

            var context = new RegistrationContext
            {
                Student = new Student { Id = 1 },
                SelectedOfferings = new List<CourseOffering> { fullOffering }
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("COURSE_CAPACITY_FULL", result.ErrorCode);
            Assert.Contains("is currently at maximum capacity (30/30 seats filled)", result.Message);
        }

        [Fact]
        public async Task RegistrationHoldRule_BlocksRegistration_WhenActiveHoldExists()
        {
            // Arrange
            var rule = new RegistrationHoldRule();
            var context = new RegistrationContext
            {
                Student = new Student { Id = 2, FullName = "Ananya Verma" },
                ActiveHolds = new List<RegistrationHold>
                {
                    new RegistrationHold
                    {
                        HoldType = HoldType.Financial,
                        Reason = "Outstanding tuition fee balance: $2,500.00",
                        IsResolved = false
                    }
                },
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 1, Course = new Course { Code = "CS101" } }
                }
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("ACTIVE_HOLD_EXISTS", result.ErrorCode);
            Assert.Contains("Financial hold", result.Message);
            Assert.Contains("Outstanding tuition fee balance", result.Message);
        }

        [Fact]
        public async Task RegistrationPeriodRule_Fails_WhenOutsideActiveDates()
        {
            // Arrange
            var rule = new RegistrationPeriodRule();
            var futurePeriod = new RegistrationPeriod
            {
                Name = "Spring 2027 Regular Registration",
                StartDate = DateTime.UtcNow.AddDays(10), // Starts in 10 days
                EndDate = DateTime.UtcNow.AddDays(20),
                IsActive = true
            };

            var context = new RegistrationContext
            {
                Student = new Student { Id = 1 },
                ActivePeriod = futurePeriod,
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 1, Course = new Course { Code = "CS101" } }
                }
            };

            // Act
            var result = await rule.ValidateAsync(context);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("REGISTRATION_NOT_STARTED", result.ErrorCode);
            Assert.Contains("Course registration has not started yet", result.Message);
        }
    }
}
