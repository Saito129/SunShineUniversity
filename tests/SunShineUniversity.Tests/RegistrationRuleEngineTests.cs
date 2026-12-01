using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using SunShineUniversity.Application.Services;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Domain.Rules;

namespace SunShineUniversity.Tests
{
    /// <summary>
    /// Tests the RegistrationRuleEngine that aggregates and executes polymorphic RegistrationRule objects.
    /// Demonstrates the Open/Closed Principle (OCP) and Strategy / Specification design pattern.
    /// </summary>
    public class RegistrationRuleEngineTests
    {
        [Fact]
        public async Task RuleEngine_ExecutesAllRegisteredRules_AndPassesWhenAllRulesSucceed()
        {
            // Arrange
            var rules = new List<RegistrationRule>
            {
                new RegistrationPeriodRule(),
                new RegistrationHoldRule(),
                new CreditLimitRule(),
                new PrerequisiteRule(),
                new ScheduleConflictRule(),
                new CourseCapacityRule()
            };

            var engine = new RegistrationRuleEngine(rules);

            var activePeriod = new RegistrationPeriod
            {
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(5),
                IsActive = true
            };

            var student = new Student { Id = 1, FullName = "Shubham Sharma" };

            var course1 = new Course { Id = 1, Code = "CS101", Credits = 4 };
            var course2 = new Course { Id = 2, Code = "MAT101", Credits = 4 };
            var course3 = new Course { Id = 3, Code = "ENG101", Credits = 4 };

            var offering1 = new CourseOffering
            {
                Id = 1,
                Course = course1,
                ScheduleDays = "Monday, Wednesday",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 30, 0),
                Capacity = 40,
                EnrolledCount = 20
            };

            var offering2 = new CourseOffering
            {
                Id = 2,
                Course = course2,
                ScheduleDays = "Tuesday, Thursday",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 30, 0),
                Capacity = 40,
                EnrolledCount = 15
            };

            var offering3 = new CourseOffering
            {
                Id = 3,
                Course = course3,
                ScheduleDays = "Friday",
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(17, 0, 0),
                Capacity = 30,
                EnrolledCount = 10
            };

            var context = new RegistrationContext
            {
                Student = student,
                ActivePeriod = activePeriod,
                MinAllowedCredits = 12,
                MaxAllowedCredits = 18,
                SelectedOfferings = new List<CourseOffering> { offering1, offering2, offering3 }, // 12 credits
                PassedCoursesHistory = new List<StudentAcademicRecord>(),
                ActiveHolds = new List<RegistrationHold>()
            };

            // Act
            var summary = await engine.EvaluateRulesAsync(context);

            // Assert
            Assert.True(summary.IsValid);
            Assert.Equal(12, summary.TotalCreditsCalculated);
            Assert.All(summary.Results, r => Assert.True(r.IsValid));
        }

        [Fact]
        public async Task RuleEngine_CatchesHoldFailure_AndShortCircuitsExecution()
        {
            // Arrange
            var rules = new List<RegistrationRule>
            {
                new RegistrationPeriodRule(),
                new RegistrationHoldRule(),
                new CreditLimitRule()
            };

            var engine = new RegistrationRuleEngine(rules);

            var activePeriod = new RegistrationPeriod
            {
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(5),
                IsActive = true
            };

            var student = new Student { Id = 2, FullName = "Ananya Verma" };

            var hold = new RegistrationHold
            {
                HoldType = HoldType.Financial,
                Reason = "Unpaid semester tuition balance: $4,200",
                IsResolved = false
            };

            var context = new RegistrationContext
            {
                Student = student,
                ActivePeriod = activePeriod,
                ActiveHolds = new List<RegistrationHold> { hold },
                SelectedOfferings = new List<CourseOffering>
                {
                    new CourseOffering { Id = 1, Course = new Course { Code = "CS101", Credits = 4 } }
                }
            };

            // Act
            var summary = await engine.EvaluateRulesAsync(context);

            // Assert
            Assert.False(summary.IsValid);
            Assert.Contains(summary.Results, r => !r.IsValid && r.ErrorCode == "ACTIVE_HOLD_EXISTS");
        }
    }
}
