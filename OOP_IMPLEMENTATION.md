# Object-Oriented Programming (OOP) Implementation & Viva Defense Guide
## Sun Shine University (SSU) Enterprise Management & Registration Portal

This document serves as the formal technical evaluation and viva guide demonstrating how the **4 Core OOP Concepts** (**Inheritance**, **Abstraction**, **Interfaces**, and **Arrays**) are integrated into the architecture of the Sun Shine University platform.

---

## 📑 Table of Contents
1. [Architectural Overview & SOLID Alignment](#1-architectural-overview--solid-alignment)
2. [Concept 1: Inheritance](#2-concept-1-inheritance)
3. [Concept 2: Abstraction & Runtime Polymorphism](#3-concept-2-abstraction--runtime-polymorphism)
4. [Concept 3: Interfaces & Dependency Inversion](#4-concept-3-interfaces--dependency-inversion)
5. [Concept 4: Meaningful Array Data Structures](#5-concept-4-meaningful-array-data-structures)
6. [Examiner Viva Q&A (Anticipated Questions & Model Answers)](#6-examiner-viva-qa)

---

## 1. Architectural Overview & SOLID Alignment

The platform follows Clean Layered Architecture:

```
[ Domain Layer ]        <-- Core entities, arrays, abstract rules (No dependencies)
       ▲
[ Application Layer ]   <-- Interfaces, DTOs, rule engine, business services
       ▲
[ Infrastructure Layer ] <-- EF Core 10, SQL Server TPH mapping, Identity, Seeder
       ▲
[ Web / UI Layer ]      <-- ASP.NET Core MVC Controllers, Razor Views, Role Areas
```

### SOLID Principles Compliance
- **S (Single Responsibility Principle):** Each business service (`CourseService`, `RegistrationService`, `FinanceService`) and each `RegistrationRule` has exactly one distinct operational responsibility.
- **O (Open/Closed Principle):** Adding a new course registration policy requires authoring a new class derived from `RegistrationRule` without modifying the core `RegistrationRuleEngine` or existing rules.
- **L (Liskov Substitution Principle):** Any derived `Person` (`Student`, `Faculty`, `AcademicAdvisor`, `Administrator`) can be substituted wherever `Person` is expected without altering program correctness.
- **I (Interface Segregation Principle):** Fine-grained interfaces (`ICourseService`, `IStudentService`, `IFacultyService`, etc.) ensure clients only depend on methods they actually invoke.
- **D (Dependency Inversion Principle):** High-level application modules depend on abstractions (`IApplicationDbContext`, service interfaces), not on concrete database implementations.

---

## 2. Concept 1: Inheritance

### Hierarchy Design
```mermaid
classDiagram
    class BaseEntity {
        +int Id
        +DateTime CreatedAt
        +DateTime? UpdatedAt
        +bool IsDeleted
    }
    class Person {
        <<abstract>>
        +string FullName
        +string Email
        +string PhoneNumber
        +string Address
        +virtual string GetDisplayTitle()
        +abstract string GetRoleSummary()*
        +virtual string GetFormattedIdentifier()
    }
    class Student {
        +string StudentNumber
        +decimal CGPA
        +int EarnedCredits
        +int CurrentSemester
        +StudentStatus StudentStatus
        +override string GetDisplayTitle()
        +override string GetRoleSummary()
        +override string GetFormattedIdentifier()
    }
    class Faculty {
        +string FacultyNumber
        +string Designation
        +string Specialization
        +string OfficeLocation
        +override string GetDisplayTitle()
        +override string GetRoleSummary()
        +override string GetFormattedIdentifier()
    }
    class AcademicAdvisor {
        +string AdvisorNumber
        +int MaxStudentCapacity
        +string OfficeHours
        +override string GetDisplayTitle()
        +override string GetRoleSummary()
        +override string GetFormattedIdentifier()
    }
    class Administrator {
        +string EmployeeNumber
        +string AdminLevel
        +string AdministrativeDepartment
        +override string GetDisplayTitle()
        +override string GetRoleSummary()
        +override string GetFormattedIdentifier()
    }

    BaseEntity <|-- Person
    Person <|-- Student
    Person <|-- Faculty
    Faculty <|-- AcademicAdvisor : Multi-level Inheritance
    Person <|-- Administrator
```

### Implementation Details & Code References
1. **Base Abstract Class:** [Person.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/Person.cs#L10-L51)
   - Cannot be instantiated directly (`public abstract class Person : BaseEntity`).
   - Declares pure abstract method `public abstract string GetRoleSummary();` forcing all derived entities to provide specialization logic.
   - Provides virtual fallback method `public virtual string GetDisplayTitle() => FullName;`.

2. **Derived Student Specialization:** [Student.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/Student.cs#L11-L62)
   - Inherits personal attributes (`FullName`, `Email`, `PhoneNumber`, `Address`).
   - Introduces academic student state: `StudentNumber`, `CGPA`, `EarnedCredits`, `StudentStatus`, `Registrations`, `RegistrationHolds`.
   - Overrides `GetDisplayTitle()` returning `"{FullName} (Student: {StudentNumber})"`.

3. **Multi-Level Inheritance (`AcademicAdvisor`):** [AcademicAdvisor.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/AcademicAdvisor.cs#L9-L43)
   - `AcademicAdvisor` inherits from `Faculty`, which inherits from `Person`, which inherits from `BaseEntity`.
   - Inherits faculty teaching fields (`Designation`, `Specialization`, `OfficeLocation`) while specializing with advisor-specific properties (`AdvisorNumber`, `MaxStudentCapacity`, `OfficeHours`, `AdvisedStudents`).

4. **Database Relational Mapping (TPH):** [ApplicationDbContext.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Infrastructure/Data/ApplicationDbContext.cs#L55-L69)
   - Uses EF Core Table-Per-Hierarchy (`TPH`) mapping with a discriminator column `PersonType`:
   ```csharp
   builder.Entity<Person>()
       .HasDiscriminator<string>("PersonType")
       .HasValue<Student>("Student")
       .HasValue<Faculty>("Faculty")
       .HasValue<AcademicAdvisor>("AcademicAdvisor")
       .HasValue<Administrator>("Administrator");
   ```

5. **Unit Test Verification:** [InheritanceTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/InheritanceTests.cs)
   - `Student_InheritsFromPerson_AndImplementsPolymorphicMethods()`
   - `Faculty_InheritsFromPerson_AndFormatsDesignationProperly()`
   - `AcademicAdvisor_MultiLevelInheritance_InheritsFromFacultyWhichInheritsFromPerson()`
   - `PolymorphicCollection_DispatchesCorrectImplementationAtRuntime()`

---

## 3. Concept 2: Abstraction & Runtime Polymorphism

### Specification / Strategy Pattern Design
```mermaid
classDiagram
    class RegistrationRule {
        <<abstract>>
        +abstract string RuleName*
        +abstract string Description*
        +virtual int Priority
        +abstract Task~RuleValidationResult~ ValidateAsync(RegistrationContext context)*
    }
    class CreditLimitRule {
        +ValidateAsync(RegistrationContext context)
    }
    class PrerequisiteRule {
        +ValidateAsync(RegistrationContext context)
    }
    class ScheduleConflictRule {
        +ValidateAsync(RegistrationContext context)
    }
    class CourseCapacityRule {
        +ValidateAsync(RegistrationContext context)
    }
    class RegistrationHoldRule {
        +ValidateAsync(RegistrationContext context)
    }
    class RegistrationPeriodRule {
        +ValidateAsync(RegistrationContext context)
    }

    RegistrationRule <|-- CreditLimitRule
    RegistrationRule <|-- PrerequisiteRule
    RegistrationRule <|-- ScheduleConflictRule
    RegistrationRule <|-- CourseCapacityRule
    RegistrationRule <|-- RegistrationHoldRule
    RegistrationRule <|-- RegistrationPeriodRule
```

### Implementation Details & Code References
1. **Abstract Base Rule:** [RegistrationRule.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Rules/RegistrationRule.cs#L60-L71)
   ```csharp
   public abstract class RegistrationRule
   {
       public abstract string RuleName { get; }
       public abstract string Description { get; }
       public virtual int Priority { get; } = 100;
       public abstract Task<RuleValidationResult> ValidateAsync(RegistrationContext context);
   }
   ```

2. **Polymorphic Rule Suite:** [ConcreteRules.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Rules/ConcreteRules.cs)
   - `CreditLimitRule` (Priority 10): Validates total credits against `MinAllowedCredits` and `MaxAllowedCredits`.
   - `PrerequisiteRule` (Priority 20): Evaluates student's passed course history against prerequisites.
   - `ScheduleConflictRule` (Priority 30): Detects timetable overlaps on shared lecture days.
   - `CourseCapacityRule` (Priority 40): Enforces section seat capacity limits.
   - `RegistrationHoldRule` (Priority 5): Early-fails if active financial or academic holds exist.
   - `RegistrationPeriodRule` (Priority 1): Ensures registrations fall within active registrar calendar dates.

3. **Rule Engine:** [RegistrationRuleEngine.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Application/Services/RegistrationRuleEngine.cs#L14-L43)
   - Injected with `IEnumerable<RegistrationRule>`:
   ```csharp
   foreach (var rule in _rules.OrderBy(r => r.Priority))
   {
       var result = await rule.ValidateAsync(context);
       summary.Results.Add(result);
       if (!result.IsValid && (result.ErrorCode == "REGISTRATION_CLOSED" || result.ErrorCode == "ACTIVE_HOLD_EXISTS"))
           break; // Fast-fail
   }
   ```

4. **Unit Test Verification:** [AbstractionRuleTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/AbstractionRuleTests.cs) and [RegistrationRuleEngineTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/RegistrationRuleEngineTests.cs)

---

## 4. Concept 3: Interfaces & Dependency Inversion

### Interface Architecture
All contracts reside in [IServices.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Application/Interfaces/IServices.cs) and [IApplicationDbContext.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Application/Interfaces/IApplicationDbContext.cs):

| Interface | Implementation | Purpose & Encapsulation |
| :--- | :--- | :--- |
| `ICourseService` | `CourseService` | Catalog queries, offerings, search, department filtering. |
| `IRegistrationService` | `RegistrationService` | In-memory basket assembly, rule engine evaluation, draft submission, add/drop. |
| `IStudentService` | `StudentService` | Student profile, academic standing, document requests. |
| `IFacultyService` | `FacultyService` | Teaching load, section rosters, student attendance recording. |
| `IAcademicAdvisorService`| `AcademicAdvisorService`| Advisee oversight, registration plan approvals/rejections. |
| `IFinanceService` | `FinanceService` | Semester invoicing, Sandbox payment clearance, auto-hold removal. |
| `IAdmissionService` | `AdmissionService` | Application intake, status tracking, 1-click applicant conversion. |
| `IReportService` | `ReportService` | Official confirmation print reports, audit log trails. |
| `IApplicationDbContext` | `ApplicationDbContext` | Decouples Application layer from Entity Framework Core infrastructure. |

### Dependency Injection Registration in `Program.cs`
In [Program.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Web/Program.cs#L36-L54):
```csharp
builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IFacultyService, FacultyService>();
builder.Services.AddScoped<IAcademicAdvisorService, AcademicAdvisorService>();
builder.Services.AddScoped<IFinanceService, FinanceService>();
builder.Services.AddScoped<IAdmissionService, AdmissionService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Register all polymorphic rules into DI collection
builder.Services.AddScoped<RegistrationRule, RegistrationPeriodRule>();
builder.Services.AddScoped<RegistrationRule, RegistrationHoldRule>();
builder.Services.AddScoped<RegistrationRule, CreditLimitRule>();
builder.Services.AddScoped<RegistrationRule, PrerequisiteRule>();
builder.Services.AddScoped<RegistrationRule, ScheduleConflictRule>();
builder.Services.AddScoped<RegistrationRule, CourseCapacityRule>();
builder.Services.AddScoped<IRegistrationRuleEngine, RegistrationRuleEngine>();
```

---

## 5. Concept 4: Meaningful Array Data Structures

Rather than relying purely on generic dynamic lists (`List<T>`), this project incorporates **two custom array data structures** that model domain operations.

### Structure 1: `FixedCourseSelection` (1D Array)
- **Source File:** [FixedCourseSelection.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/DataStructures/FixedCourseSelection.cs)
- **Domain Purpose:** Manages a student's active semester course basket during the course registration workflow. An undergraduate student is bounded to a maximum of 12 course selections per term.
- **Key Operations:**
  1. **Fixed Size Array Allocation:**
     ```csharp
     private const int MaxCapacity = 12;
     private readonly CourseOffering?[] _selectedCourses = new CourseOffering?[MaxCapacity];
     ```
  2. **Boundary & Capacity Enforcement:**
     ```csharp
     if (IsFull) throw new InvalidOperationException($"Cannot add course: array has reached capacity of {MaxCapacity}.");
     ```
  3. **Linear Traversal & Duplicate Detection:**
     ```csharp
     for (int i = 0; i < MaxCapacity; i++)
     {
         if (_selectedCourses[i] != null && _selectedCourses[i]!.Id == course.Id)
             return false;
     }
     ```
  4. **Array Compaction on Element Removal:**
     When an element is removed from slot `k`, downstream elements are shifted leftward to eliminate gaps and keep the active segment contiguous:
     ```csharp
     private void CompactArray()
     {
         int writeIndex = 0;
         for (int readIndex = 0; readIndex < MaxCapacity; readIndex++)
         {
             if (_selectedCourses[readIndex] != null)
             {
                 if (writeIndex != readIndex)
                 {
                     _selectedCourses[writeIndex] = _selectedCourses[readIndex];
                     _selectedCourses[readIndex] = null;
                 }
                 writeIndex++;
             }
         }
     }
     ```

### Structure 2: `WeeklyTimetableMatrix` (2D Array)
- **Source File:** [WeeklyTimetableMatrix.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/DataStructures/WeeklyTimetableMatrix.cs)
- **Domain Purpose:** Models the university's weekly 5-day lecture timetable across 8 hourly periods (8:00 AM to 4:00 PM).
- **Key Operations:**
  1. **2D Array Allocation:**
     ```csharp
     public const int DaysPerWeek = 5;      // Mon(0), Tue(1), Wed(2), Thu(3), Fri(4)
     public const int PeriodsPerDay = 8;    // 08:00 to 16:00
     private readonly TimetableSlot?[,] _grid = new TimetableSlot?[DaysPerWeek, PeriodsPerDay];
     ```
  2. **Bounds Checking:**
     ```csharp
     if (dayIndex < 0 || dayIndex >= DaysPerWeek) throw new ArgumentOutOfRangeException(...);
     if (periodIndex < 0 || periodIndex >= PeriodsPerDay) throw new ArgumentOutOfRangeException(...);
     ```
  3. **Direct Coordinate Conflict Detection:**
     ```csharp
     public bool HasConflict(int dayIndex, int periodIndex) => _grid[dayIndex, periodIndex] != null;
     ```

- **Unit Test Verification:** [ArrayComponentTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/ArrayComponentTests.cs) (10 tests covering capacity limits, compaction, conflict detection, out-of-bounds exceptions).

---

## 6. Examiner Viva Q&A

### Q1: Why did you use an abstract class for `Person` and `RegistrationRule` instead of interfaces?
> **Answer:**
> An abstract class is chosen when derived classes share **common state and default behavior**, whereas an interface only defines an uninstantiated method contract.
> - For `Person`, all university stakeholders share common fields (`FullName`, `Email`, `PhoneNumber`, `Address`, `Audit fields`) and reusable methods like `GetFormattedIdentifier()`.
> - For `RegistrationRule`, each rule requires common metadata (`RuleName`, `Description`, `Priority`) and a shared execution contract (`ValidateAsync`). Using an abstract class allows priority sorting and common properties across all rules while enforcing polymorphic implementation of `ValidateAsync`.

---

### Q2: How does the application prevent multiple cascade path cycles in SQL Server?
> **Answer:**
> In relational databases like SQL Server, self-referencing foreign keys (such as `Student.AcademicAdvisorId` referencing another row in the same `Persons` table) cannot use `ON DELETE CASCADE` or `ON DELETE SET NULL`, as this causes SQL Error 1785 (cycles or multiple cascade paths).
> In `ApplicationDbContext.cs`, we explicitly configured `.OnDelete(DeleteBehavior.NoAction)` and `.OnDelete(DeleteBehavior.Restrict)` on foreign keys to break cyclic dependencies and enforce referential integrity safely.

---

### Q3: What is Array Compaction in `FixedCourseSelection` and why is it necessary?
> **Answer:**
> In a fixed-length array, removing an element from the middle (e.g. index 2 of 5 items) creates an empty `null` gap. If unmanaged, subsequent iterations would either encounter `NullReferenceExceptions` or require continuous `null` checking.
> Our `CompactArray()` method implements a two-pointer algorithm: a `readIndex` iterates through the array while a `writeIndex` tracks the next contiguous available slot. Non-null elements are shifted leftward and trailing slots are reset to `null`. This ensures `Count` accurately reflects the continuous segment `[0..Count-1]`.

---

### Q4: How does your implementation demonstrate the Open/Closed Principle (OCP)?
> **Answer:**
> The `IRegistrationRuleEngine` depends on `IEnumerable<RegistrationRule>`. If the university introduces a new regulation (e.g., `GpaThresholdRule` or `VaccinationHoldRule`), we simply author a new class inheriting from `RegistrationRule` and register it in `Program.cs`. Neither `RegistrationRuleEngine`, `RegistrationService`, nor any existing rules need to be modified or recompiled, satisfying OCP.

---

### Q5: How does the simulated Sandbox Payment Gateway work?
> **Answer:**
> In `FinanceService.cs`, when a student initiates a fee payment (`ProcessSandboxPaymentAsync`), the system:
> 1. Validates the invoice status and requested payment amount.
> 2. Generates an official `PaymentRecord` with a unique transaction reference code (`TXN-...`).
> 3. Increments `PaidAmount` on `StudentInvoice`.
> 4. If the invoice balance reaches zero, marks the invoice `Paid` and automatically queries and resolves any active `HoldType.Financial` registration holds associated with the student, restoring their registration eligibility immediately.
