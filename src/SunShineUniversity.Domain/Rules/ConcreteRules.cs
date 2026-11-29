using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SunShineUniversity.Domain.Rules
{
    /// <summary>
    /// Validates that total selected credits are within minimum and maximum programme thresholds.
    /// Derived from abstract RegistrationRule.
    /// </summary>
    public class CreditLimitRule : RegistrationRule
    {
        public override string RuleName => "Credit Limit Validation Rule";
        public override string Description => "Enforces allowed semester credit load (12 to 18 credits standard).";
        public override int Priority => 10;

        public override Task<RuleValidationResult> ValidateAsync(RegistrationContext context)
        {
            int totalCredits = context.SelectedOfferings.Sum(o => o.Course?.Credits ?? 0);

            if (totalCredits > context.MaxAllowedCredits)
            {
                return Task.FromResult(RuleValidationResult.Failure(
                    RuleName,
                    $"Selected course load of {totalCredits} credits exceeds maximum allowed limit of {context.MaxAllowedCredits} credits.",
                    "CREDIT_LIMIT_EXCEEDED"));
            }

            if (totalCredits < context.MinAllowedCredits && context.SelectedOfferings.Count > 0)
            {
                return Task.FromResult(RuleValidationResult.Failure(
                    RuleName,
                    $"Selected course load of {totalCredits} credits is below minimum requirement of {context.MinAllowedCredits} credits.",
                    "MINIMUM_CREDITS_NOT_MET"));
            }

            return Task.FromResult(RuleValidationResult.Success(RuleName));
        }
    }

    /// <summary>
    /// Validates prerequisite courses have been completed before enrollment.
    /// Derived from abstract RegistrationRule.
    /// </summary>
    public class PrerequisiteRule : RegistrationRule
    {
        public override string RuleName => "Academic Prerequisite Validation Rule";
        public override string Description => "Verifies student has passed all mandatory prerequisite subjects.";
        public override int Priority => 20;

        public override Task<RuleValidationResult> ValidateAsync(RegistrationContext context)
        {
            var passedCourseIds = context.PassedCoursesHistory
                .Where(h => h.IsPassed)
                .Select(h => h.CourseId)
                .ToHashSet();

            foreach (var offering in context.SelectedOfferings)
            {
                if (offering.Course?.Prerequisites == null || !offering.Course.Prerequisites.Any())
                    continue;

                foreach (var prereq in offering.Course.Prerequisites)
                {
                    if (!passedCourseIds.Contains(prereq.PrerequisiteCourseId))
                    {
                        string prereqCode = prereq.PrerequisiteCourse?.Code ?? $"Course ID #{prereq.PrerequisiteCourseId}";
                        return Task.FromResult(RuleValidationResult.Failure(
                            RuleName,
                            $"Prerequisite not satisfied for '{offering.Course.Code} - {offering.Course.Title}'. You must first complete and pass {prereqCode}.",
                            "PREREQUISITE_MISSING"));
                    }
                }
            }

            return Task.FromResult(RuleValidationResult.Success(RuleName));
        }
    }

    /// <summary>
    /// Detects overlapping schedule times and days between selected courses.
    /// Derived from abstract RegistrationRule.
    /// </summary>
    public class ScheduleConflictRule : RegistrationRule
    {
        public override string RuleName => "Timetable Schedule Conflict Rule";
        public override string Description => "Detects overlapping timetable hours and days among selected courses.";
        public override int Priority => 30;

        public override Task<RuleValidationResult> ValidateAsync(RegistrationContext context)
        {
            var offerings = context.SelectedOfferings.ToList();

            for (int i = 0; i < offerings.Count; i++)
            {
                for (int j = i + 1; j < offerings.Count; j++)
                {
                    var o1 = offerings[i];
                    var o2 = offerings[j];

                    // Check if days overlap
                    var days1 = (o1.ScheduleDays ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var days2 = (o2.ScheduleDays ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    var commonDays = days1.Intersect(days2, StringComparer.OrdinalIgnoreCase).ToList();
                    if (commonDays.Any())
                    {
                        // Time overlap check: start1 < end2 && start2 < end1
                        if (o1.StartTime < o2.EndTime && o2.StartTime < o1.EndTime)
                        {
                            return Task.FromResult(RuleValidationResult.Failure(
                                RuleName,
                                $"Schedule conflict detected on [{string.Join(", ", commonDays)}] between '{o1.Course?.Code} ({o1.StartTime:hh\\:mm}-{o1.EndTime:hh\\:mm})' and '{o2.Course?.Code} ({o2.StartTime:hh\\:mm}-{o2.EndTime:hh\\:mm})'.",
                                "TIMETABLE_OVERLAP"));
                        }
                    }
                }
            }

            return Task.FromResult(RuleValidationResult.Success(RuleName));
        }
    }

    /// <summary>
    /// Validates course enrollment capacity against section limits.
    /// Derived from abstract RegistrationRule.
    /// </summary>
    public class CourseCapacityRule : RegistrationRule
    {
        public override string RuleName => "Course Capacity Validation Rule";
        public override string Description => "Ensures sections have available seats unless student joins waitlist.";
        public override int Priority => 40;

        public override Task<RuleValidationResult> ValidateAsync(RegistrationContext context)
        {
            foreach (var offering in context.SelectedOfferings)
            {
                if (offering.IsFull)
                {
                    return Task.FromResult(RuleValidationResult.Failure(
                        RuleName,
                        $"Course offering '{offering.Course?.Code} - {offering.Course?.Title}' is currently at maximum capacity ({offering.Capacity}/{offering.Capacity} seats filled). Please select another section or join the waitlist.",
                        "COURSE_CAPACITY_FULL"));
                }
            }

            return Task.FromResult(RuleValidationResult.Success(RuleName));
        }
    }

    /// <summary>
    /// Checks for academic, financial or disciplinary holds blocking registration.
    /// Derived from abstract RegistrationRule.
    /// </summary>
    public class RegistrationHoldRule : RegistrationRule
    {
        public override string RuleName => "Registration Academic & Financial Hold Rule";
        public override string Description => "Blocks registration if active administrative holds exist on student account.";
        public override int Priority => 5;

        public override Task<RuleValidationResult> ValidateAsync(RegistrationContext context)
        {
            var unresolvedHold = context.ActiveHolds.FirstOrDefault(h => !h.IsResolved);
            if (unresolvedHold != null)
            {
                return Task.FromResult(RuleValidationResult.Failure(
                    RuleName,
                    $"Registration blocked by active {unresolvedHold.HoldType} hold. Reason: '{unresolvedHold.Reason}'. Please resolve this hold before proceeding.",
                    "ACTIVE_HOLD_EXISTS"));
            }

            return Task.FromResult(RuleValidationResult.Success(RuleName));
        }
    }

    /// <summary>
    /// Validates that registration is performed within an active calendar registration window.
    /// Derived from abstract RegistrationRule.
    /// </summary>
    public class RegistrationPeriodRule : RegistrationRule
    {
        public override string RuleName => "Academic Calendar Registration Period Rule";
        public override string Description => "Enforces open registration window dates defined by Registrar.";
        public override int Priority => 1;

        public override Task<RuleValidationResult> ValidateAsync(RegistrationContext context)
        {
            var now = DateTime.UtcNow;

            if (context.ActivePeriod == null || !context.ActivePeriod.IsActive)
            {
                return Task.FromResult(RuleValidationResult.Failure(
                    RuleName,
                    "Course registration is currently closed for this semester. No active registration period found.",
                    "REGISTRATION_CLOSED"));
            }

            if (now < context.ActivePeriod.StartDate)
            {
                return Task.FromResult(RuleValidationResult.Failure(
                    RuleName,
                    $"Course registration has not started yet. Opens on {context.ActivePeriod.StartDate:dd MMM yyyy}.",
                    "REGISTRATION_NOT_STARTED"));
            }

            if (now > context.ActivePeriod.EndDate)
            {
                return Task.FromResult(RuleValidationResult.Failure(
                    RuleName,
                    $"Registration deadline passed on {context.ActivePeriod.EndDate:dd MMM yyyy}. Contact the Registrar for late registration petitions.",
                    "REGISTRATION_EXPIRED"));
            }

            return Task.FromResult(RuleValidationResult.Success(RuleName));
        }
    }
}
