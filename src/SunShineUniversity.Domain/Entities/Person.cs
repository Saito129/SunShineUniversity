using System;
using SunShineUniversity.Domain.Common;

namespace SunShineUniversity.Domain.Entities
{
    /// <summary>
    /// Abstract Base Entity representing a Person in the university hierarchy.
    /// Demonstrates OOP Inheritance & Abstraction.
    /// </summary>
    public abstract class Person : BaseEntity
    {
        public string UserId { get; set; } = string.Empty; // ASP.NET Identity User Id
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string ProfilePhotoPath { get; set; } = string.Empty;

        protected Person() { }

        protected Person(string fullName, string email, string phoneNumber, string address)
        {
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            Address = address;
        }

        /// <summary>
        /// Polymorphic method providing display title across Person specializations.
        /// </summary>
        public virtual string GetDisplayTitle()
        {
            return FullName;
        }

        /// <summary>
        /// Abstract or virtual method returning the specific role summary.
        /// </summary>
        public abstract string GetRoleSummary();

        /// <summary>
        /// Formatted identifier string.
        /// </summary>
        public virtual string GetFormattedIdentifier()
        {
            return $"PERSON-{Id:D5}";
        }
    }
}
