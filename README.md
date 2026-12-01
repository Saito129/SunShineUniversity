# Sun Shine University (SSU) — Enterprise University Management & Course Registration Portal

[![.NET 10 LTS](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![EF Core 10](https://img.shields.io/badge/EF%20Core-10.0.0-512BD4?logo=nuget&logoColor=white)](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server%20LocalDB-CC292B?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Tests Passing](https://img.shields.io/badge/Unit%20Tests-27%20Passed-success?logo=xunit&logoColor=white)](tests/SunShineUniversity.Tests)
[![Live Demo](https://img.shields.io/badge/Live%20Demo-Online-brightgreen?logo=cloudflare&logoColor=white)](https://input-mighty-wishlist-clearing.trycloudflare.com)

> 🌐 **Live Website URL:** [https://input-mighty-wishlist-clearing.trycloudflare.com](https://input-mighty-wishlist-clearing.trycloudflare.com)  
> *Active and accessible worldwide with all dynamic features, department pavilions, and seeded demo accounts.*

Welcome to the **Sun Shine University (SSU)** Enterprise Management & Course Registration Portal. This dynamic, end-to-end university web platform is engineered using modern **.NET 10 LTS**, **C# 14**, **Entity Framework Core 10**, and **SQL Server**. The solution is built strictly on **Clean Layered Architecture** and demonstrates the 4 fundamental Object-Oriented Programming (OOP) principles mandated in computer science university curricula: **Inheritance**, **Abstraction**, **Interfaces**, and **Arrays**.

---

## 🏛️ System Architecture & Projects

The solution contains 5 distinct projects adhering to the Clean Architecture (Dependency Rule inward toward Domain):

```mermaid
graph TD
    Web["SunShineUniversity.Web\n(ASP.NET Core MVC 10 UI, Areas, Controllers, Views)"] --> Application["SunShineUniversity.Application\n(Services, DTOs, Business Rules, Interfaces)"]
    Web --> Infrastructure["SunShineUniversity.Infrastructure\n(EF Core 10, SQL Server, Identity, Seeder)"]
    Infrastructure --> Application
    Infrastructure --> Domain["SunShineUniversity.Domain\n(Entities, DataStructures, Rules, Enums)"]
    Application --> Domain
    Tests["SunShineUniversity.Tests\n(xUnit Test Suites & Mocking)"] --> Application
    Tests --> Infrastructure
    Tests --> Domain
```

1. [src/SunShineUniversity.Domain](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain):
   Core domain entities, custom array-based data structures, abstract business rules, and domain enums with **zero external dependencies**.
2. [src/SunShineUniversity.Application](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Application):
   Service interfaces, DTOs, concrete business logic services, registration rule engine, and application contracts.
3. [src/SunShineUniversity.Infrastructure](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Infrastructure):
   `ApplicationDbContext`, Table-Per-Hierarchy (TPH) inheritance mappings, EF Core Fluent API configurations, ASP.NET Core Identity store, and comprehensive database seeder.
4. [src/SunShineUniversity.Web](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Web):
   ASP.NET Core MVC web application with custom brand styling (Midnight Navy `#10243A`, Royal Blue `#2457C5`, Warm Gold `#D8A744`), responsive Razor layouts, interactive modals, client-side AJAX validation, and 4 specialized role-based areas (`/Student`, `/Faculty`, `/Advisor`, `/Admin`).
5. [tests/SunShineUniversity.Tests](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests):
   27 unit and integration tests covering the 4 OOP concepts and database operations.

---

## 🎯 4 Core OOP Concepts Implementation

A dedicated defense document is available at [OOP_IMPLEMENTATION.md](file:///c:/Down-App/Project_DotNet/OOP_IMPLEMENTATION.md). Below is a summary:

### 1. Inheritance
- **Base Abstract Entity:** [Person.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/Person.cs) defines identity, personal attributes, and polymorphic methods `GetDisplayTitle()`, `GetRoleSummary()`, and `GetFormattedIdentifier()`.
- **Derived Entities:**
  - [Student.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/Student.cs): Extends `Person` with CGPA, Earned Credits, Current Semester, Programme, and Holds.
  - [Faculty.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/Faculty.cs): Extends `Person` with Faculty Number, Academic Rank/Designation, Department, and Office Location.
  - [AcademicAdvisor.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/AcademicAdvisor.cs): **Multi-level inheritance** (`AcademicAdvisor` -> `Faculty` -> `Person` -> `BaseEntity`), adding Advisee rosters, office hours, and approval workflows.
  - [Administrator.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Entities/Administrator.cs): Extends `Person` with Employee Number, Admin Level, and Administrative Authority.

### 2. Abstraction & Runtime Polymorphism
- **Abstract Base Rule:** [RegistrationRule.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Rules/RegistrationRule.cs) declares the abstract validation contract `ValidateAsync(RegistrationContext context)`.
- **Concrete Polymorphic Rules:** [ConcreteRules.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/Rules/ConcreteRules.cs):
  1. `CreditLimitRule`: Enforces minimum (12) and maximum (18-21) semester credit boundaries.
  2. `PrerequisiteRule`: Verifies completed and passed prerequisite subjects.
  3. `ScheduleConflictRule`: Detects time and day overlaps across course offerings.
  4. `CourseCapacityRule`: Verifies seat availability against section capacity limits.
  5. `RegistrationHoldRule`: Blocks registration if active financial, academic, or disciplinary holds exist.
  6. `RegistrationPeriodRule`: Validates that registration is performed within an open academic calendar window.
- **Rule Engine:** [RegistrationRuleEngine.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Application/Services/RegistrationRuleEngine.cs) aggregates rules via Dependency Injection and executes them polymorphically.

### 3. Interfaces & Dependency Inversion (SOLID)
- Defined in [IServices.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Application/Interfaces/IServices.cs):
  - `ICourseService`: Course catalog, offerings, prerequisites, search.
  - `IRegistrationService`: Course basket validation, drafting, add/drop, withdrawal, waitlist.
  - `IStudentService`: Profile, academic status, records, document petitions.
  - `IFacultyService`: Teaching assignments, roster retrieval, attendance submission.
  - `IAcademicAdvisorService`: Assigned student cohorts, course plan approval/rejection.
  - `IFinanceService`: Fee calculation, invoicing, Sandbox payment clearance, hold resolution.
  - `IAdmissionService`: Multi-step applications, status tracking, 1-click applicant conversion.
  - `IReportService`: Audit trails, enrollment statistics, confirmation reports.
  - `IApplicationDbContext`: Abstract data access contract decoupling Application from EF Core.

### 4. Meaningful Array Data Structures
- **1D Array:** [FixedCourseSelection.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/DataStructures/FixedCourseSelection.cs)
  - Fixed-length array (`CourseOffering?[12]`) modeling student course registration basket.
  - Implements capacity enforcement (max 12), boundary checks, duplicate prevention via linear search, and **Array Compaction** (shifting non-null elements leftward upon removal).
- **2D Array Matrix:** [WeeklyTimetableMatrix.cs](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Domain/DataStructures/WeeklyTimetableMatrix.cs)
  - `TimetableSlot?[5, 8]` 2D array grid representing 5 working days (Monday-Friday) and 8 daily lecture periods.
  - Implements coordinate-based collision detection and timetable visualization.

---

## 🚀 Key Portal Features & User Journeys

### 1. Public University Website (`/`)
- **Homepage:** Futuristic hero section with campus banner, official crest, university stats, department showcases, academic programmes, recent news, and dynamic FAQ accordion.
- **About SSU:** Mission, vision, core values, leadership team, and campus facilities.
- **Academics & Programmes:** Comprehensive curriculum view, credit breakdowns, course catalog.
- **Faculty Directory:** Searchable list of distinguished professors with academic rank, office location, and research specializations.
- **Admissions Workflow:**
  - Multi-step online application form (`/Admissions/Apply`).
  - Real-time application tracker with Application Number lookup (`/Admissions/Status`).

### 2. Student Portal (`/Student`)
- **Dashboard:** Academic overview, CGPA, earned credits, enrolled courses, active hold alerts, announcements.
- **Course Catalogue:** Search and filter available subjects with prerequisite indicators.
- **Course Registration Workspace:** Interactive course picker utilizing `FixedCourseSelection` with live AJAX validation against all 6 polymorphic rules.
- **Official Registration Confirmation Report:** Formatted printable confirmation document with university crest, student metadata, course table, and advisor signature section (`/Student/Dashboard/ConfirmationReport`).
- **Add / Drop / Withdrawal:** Manage course enrollments with real-time deadline checks.
- **Weekly Timetable:** Interactive visual timetable rendered from `WeeklyTimetableMatrix`.
- **Fee Details & Sandbox Payment:** View semester fee breakdown, outstanding balances, and clear dues using a simulated **Sandbox Payment Gateway** that automatically resolves financial holds.

### 3. Faculty Portal (`/Faculty`)
- **Assigned Courses:** Overview of assigned courses and section capacities.
- **Section Rosters:** Downloadable list of enrolled students per section with contact details.
- **Attendance Management:** Date-based student attendance entry and attendance percentage calculation.
- **Teaching Schedule:** Weekly schedule visualization.

### 4. Academic Advisor Portal (`/Advisor`)
- **Cohort Dashboard:** Overview of assigned advisees, student statuses, and pending registration plans.
- **Course Plan Review:** Inspect student proposed course registrations, review credit loads, and execute **1-Click Approval**, **Rejection**, or **Change Request** with feedback comments.

### 5. Central Administration Portal (`/Admin`)
- **Governance Dashboard:** Analytics cards with **Chart.js interactive visualizations** (Departmental student distribution and registration status breakdown).
- **Student & Faculty Management:** Directory management, status updates, and profile inspections.
- **Admissions Review:** Review incoming applications with **1-Click Applicant Acceptance & Student Conversion** (automatically creating user account, student ID, and enrollments).
- **Finance & Holds:** Fee collection metrics, invoice records, and manual hold placement/release.
- **System Audit Logs:** Searchable audit trail of administrative actions.

---

## 🔑 Demonstration Accounts & Quick Login Switcher

For examiner evaluation, a **1-Click Quick Login Switcher** is provided directly on the login page (`/Account/Login`), pre-filling credentials for all personas:

| Role | Username / Email | Password | Persona & Features to Test |
| :--- | :--- | :--- | :--- |
| **Student (Clean)** | `student1@sunshine.edu` | `Student@SSU2026!` | Shubham Sharma: Sem 3, passed prereqs, 0 hold, ready to register courses. |
| **Student (With Hold)** | `student2@sunshine.edu` | `Student@SSU2026!` | Maya Lin: Sem 1, has unpaid tuition invoice to test sandbox fee payment & hold clearance. |
| **Academic Advisor** | `advisor.cs@sunshine.edu` | `Advisor@SSU2026!` | Dr. Alan Turing: Review, approve, or reject student registration plans. |
| **Faculty Member** | `faculty.cs@sunshine.edu` | `Faculty@SSU2026!` | Prof. Grace Hopper: View teaching timetable, section roster, mark attendance. |
| **University Admin** | `admin@sunshine.edu` | `Admin@SSU2026!` | System Administrator: Full system oversight, Chart.js metrics, user management. |
| **Registrar** | `registrar@sunshine.edu` | `Registrar@SSU2026!` | Academic Registrar: Admissions approval, 1-click applicant student conversion. |
| **Finance Officer** | `finance@sunshine.edu` | `Finance@SSU2026!` | Finance Officer: Invoicing, fee structures, payment tracking. |

---

## 🛠️ Getting Started & Local Setup

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (or .NET 11 SDK with `net10.0` targeting pack).
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) or SQL Server Express/Developer.

### 1. Clone & Navigate
```powershell
cd C:\Down-App\Project_DotNet
```

### 2. Verify Database Connection
The connection string in [appsettings.json](file:///c:/Down-App/Project_DotNet/src/SunShineUniversity.Web/appsettings.json) defaults to LocalDB:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SunShineUniversityDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
}
```

### 3. Run Unit & Integration Tests
Execute the comprehensive test suite verifying OOP concepts and database access:
```powershell
dotnet test SunShineUniversity.slnx
```
*(All 27 tests will execute and pass in ~2 seconds)*

### 4. Run the Web Application
```powershell
dotnet run --project src/SunShineUniversity.Web/SunShineUniversity.Web.csproj
```

Open your browser and navigate to:
**`http://localhost:5153`** (or port displayed in terminal output).

> **Note on Database Initialization:**
> On first application startup, `DbInitializer.SeedAsync()` automatically creates `SunShineUniversityDb` and populates all sample departments, programmes, courses, offerings, timetables, fee structures, and demonstration user accounts. No manual SQL script execution is required.

---

## 🧪 Test Suite Summary

The unit and integration test suite resides in [tests/SunShineUniversity.Tests](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests):

| Test Suite | File | Concepts Tested |
| :--- | :--- | :--- |
| **Inheritance Tests** | [InheritanceTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/InheritanceTests.cs) | `Person` base abstract class, `Student`, `Faculty`, `AcademicAdvisor` multi-level inheritance, `Administrator`, polymorphic title formatting, Liskov Substitution Principle. |
| **Abstraction Tests** | [AbstractionRuleTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/AbstractionRuleTests.cs) | 6 derived implementations of `RegistrationRule` (`CreditLimit`, `Prerequisite`, `ScheduleConflict`, `CourseCapacity`, `RegistrationHold`, `RegistrationPeriod`). |
| **Array Tests** | [ArrayComponentTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/ArrayComponentTests.cs) | 1D fixed-length array `FixedCourseSelection` (bounds check, capacity limit 12, duplicate detection, linear search, compaction) and 2D matrix `WeeklyTimetableMatrix` (5x8 grid conflict detection). |
| **Rule Engine Tests** | [RegistrationRuleEngineTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/RegistrationRuleEngineTests.cs) | Strategy / Specification aggregation, polymorphic execution, priority ordering, early exit on blocking holds. |
| **Database Tests** | [DatabaseIntegrationTests.cs](file:///c:/Down-App/Project_DotNet/tests/SunShineUniversity.Tests/DatabaseIntegrationTests.cs) | EF Core 10 relational mapping, LocalDB connectivity, querying entities. |

---

## 🎨 Brand & Visual Assets Integration

All provided photographs from the `Images/` directory have been deployed to `src/SunShineUniversity.Web/wwwroot/images/` and integrated into their respective website sections:

| Asset Name | Local File Path | Website Section & Display Usage |
| :--- | :--- | :--- |
| **Main Campus Range & Grand Arch** | `wwwroot/images/campus-hero.png` & `campus-range.png` | **Homepage Hero Banner**, **About SSU Master Plan**, **Campus Life Header**, **Admissions Invitation Card**, and **Contact Location Card**. *Replaces previous Solaris rendering.* |
| **University Official Crest** | `wwwroot/images/ssu-crest.png` | **Sticky Navbar Brand**, **Footer**, **Hero Crest**, **Login Portal**, and **Printable Registration Confirmation Report**. |
| **Faculty of Engineering Pavilion** | `wwwroot/images/dept-engineering.png` | **Homepage Department Showcase**, **Academics Department Card**, **About Campus Rings Gallery**, and **Admin Infrastructure Overview**. (Mechanical, Civil, Electrical, Chemical labs). |
| **School of Technology & AI** | `wwwroot/images/dept-technology.png` | **Homepage Department Showcase**, **Academics Department Card**, **Degree Catalog Cards**, and **Student/Faculty Portals**. (AI, Robotics, Big Data, Cyber, Quantum). |
| **School of Aerospace Sciences** | `wwwroot/images/dept-aerospace.png` | **Homepage Department Showcase**, **Academics Department Card**, **About Campus Gallery**, and **Aerospace Degrees**. (Rocket, Supersonic Hangar, Spacecraft). |
| **Faculty of Medical Sciences** | `wwwroot/images/dept-medical.png` | **Homepage Department Showcase**, **Academics Department Card**, **About Campus Gallery**, and **Biomedical Degrees**. (Clinical Simulation, Anatomy Lab, Diagnostics). |
| **School of Nanosciences** | `wwwroot/images/dept-nanosciences.png` | **Homepage Department Showcase**, **Academics Department Card**, **About Campus Gallery**, and **Nanotech Degrees**. (Cleanroom, Quantum Materials, Nanoelectronics). |
| **Faculty of Humanities & Social Sciences** | `wwwroot/images/dept-humanities.png` | **Homepage Department Showcase**, **Academics Department Card**, **About Campus Gallery**, and **Humanities Degrees**. (Philosophy, Civilization Library, Media Studies). |
| **Central Canteen & Dining Dome** | `wwwroot/images/facility-canteen.png` | **Homepage Campus Facilities Showcase** and **Campus Life Featured Dining Section**. (3,000-seat domed food court, organic salad bar, barista lounge). |
| **Smart Amphitheater & Auditorium** | `wwwroot/images/facility-lecture-hall.png` | **Homepage Campus Facilities Showcase**, **Academics Smart Classrooms Section**, and **Campus Life Learning Innovation**. (Curved scientific screen, SSU crest student terminals). |
| **Six Specialized Research Pavilions** | `wwwroot/images/campus-faculties-grid.png` & `campus-faculties-aerial.png` | **About SSU Architectural Master Plan**, **Homepage Campus Infrastructure**, and **Campus Life Research Rings**. |

### Official Brand Color Palette
- **Primary Midnight Navy:** `#10243A`
- **Royal Blue Accent:** `#2457C5`
- **Academic Warm Gold:** `#D8A744`
- **Teal / Emerald State Accent:** `#158A78`
- **Slate Gray Border:** `#E2E8F0`
- **Soft Off-White Background:** `#F6F8FB`

---

## 📄 License & Attribution
Designed and engineered for **Sun Shine University (SSU)** Academic Evaluation and Enterprise University Management. All rights reserved.
