using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SunShineUniversity.Domain.Entities;

namespace SunShineUniversity.Domain.Rules
{
    /// <summary>
    /// Context object holding all data required for registration rule evaluation.
    /// </summary>
    public class RegistrationContext
    {
        public Student Student { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
        public RegistrationPeriod? ActivePeriod { get; set; }
        
        /// <summary>
        /// Courses the student has chosen for the semester.
        /// </summary>
        public List<CourseOffering> SelectedOfferings { get; set; } = new();

        /// <summary>
        /// Historical passed courses for prerequisite checking.
        /// </summary>
        public List<StudentAcademicRecord> PassedCoursesHistory { get; set; } = new();

        /// <summary>
        /// Active holds placed on the student.
        /// </summary>
        public List<RegistrationHold> ActiveHolds { get; set; } = new();

        /// <summary>
        /// Current academic standing credit limits.
        /// </summary>
        public int MaxAllowedCredits { get; set; } = 18;
        public int MinAllowedCredits { get; set; } = 12;
    }

    /// <summary>
    /// Result structure for an individual rule validation.
    /// </summary>
    public class RuleValidationResult
    {
        public bool IsValid { get; set; }
        public string RuleName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;

        public static RuleValidationResult Success(string ruleName) =>
            new() { IsValid = true, RuleName = ruleName, Message = "Validation passed." };

        public static RuleValidationResult Failure(string ruleName, string message, string errorCode = "VALIDATION_FAILED") =>
            new() { IsValid = false, RuleName = ruleName, Message = message, ErrorCode = errorCode };
    }

    /// <summary>
    /// Abstract Base Class demonstrating the OOP Abstraction principle.
    /// Defines the contract and common properties for all registration business rules.
    /// </summary>
    public abstract class RegistrationRule
    {
        public abstract string RuleName { get; }
        public abstract string Description { get; }
        public virtual int Priority { get; } = 100;

        /// <summary>
        /// Pure abstract method that each concrete validation rule must implement.
        /// Demonstrates OOP Abstraction and Polymorphism.
        /// </summary>
        public abstract Task<RuleValidationResult> ValidateAsync(RegistrationContext context);
    }
}
