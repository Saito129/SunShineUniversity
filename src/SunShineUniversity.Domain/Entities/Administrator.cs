namespace SunShineUniversity.Domain.Entities
{
    /// <summary>
    /// Administrator entity derived from Person.
    /// Demonstrates Inheritance for academic staff / registrar / finance officers.
    /// </summary>
    public class Administrator : Person
    {
        public string EmployeeNumber { get; set; } = string.Empty; // e.g. SSU-ADM-01
        public string AdministrativeDepartment { get; set; } = "Office of Academic Registrar"; // Registrar, Finance, Admissions, System
        public string AdminLevel { get; set; } = "Senior Administrator"; // Registrar, FinanceOfficer, AdmissionsOfficer, SuperAdmin

        public Administrator() : base() { }

        public Administrator(string fullName, string email, string phoneNumber, string address, string employeeNumber, string administrativeDepartment, string adminLevel)
            : base(fullName, email, phoneNumber, address)
        {
            EmployeeNumber = employeeNumber;
            AdministrativeDepartment = administrativeDepartment;
            AdminLevel = adminLevel;
        }

        public override string GetDisplayTitle()
        {
            return $"{AdminLevel} - {FullName}";
        }

        public override string GetRoleSummary()
        {
            return $"{AdminLevel} in {AdministrativeDepartment}. Employee ID: {EmployeeNumber}.";
        }

        public override string GetFormattedIdentifier()
        {
            return EmployeeNumber;
        }
    }
}
