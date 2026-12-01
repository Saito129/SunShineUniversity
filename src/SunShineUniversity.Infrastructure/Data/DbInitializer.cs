using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Infrastructure.Identity;

namespace SunShineUniversity.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            try
            {
                if (!await context.Database.CanConnectAsync())
                {
                    await context.Database.EnsureCreatedAsync();
                }
                else
                {
                    // Verify schema is intact
                    _ = await context.Persons.AnyAsync();
                }
            }
            catch
            {
                // Incomplete or corrupted schema from previous failed attempt: clean recreate
                await context.Database.EnsureDeletedAsync();
                await context.Database.EnsureCreatedAsync();
            }

            // 1. Seed Identity Roles
            string[] roles = new[]
            {
                "SystemAdministrator",
                "Registrar",
                "FinanceOfficer",
                "AcademicAdvisor",
                "Faculty",
                "Student",
                "Applicant"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Academic Calendar
            AcademicYear? academicYear = await context.AcademicYears.FirstOrDefaultAsync(y => y.YearName == "2026-2027");
            if (academicYear == null)
            {
                academicYear = new AcademicYear
                {
                    YearName = "2026-2027",
                    StartDate = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2027, 7, 31, 0, 0, 0, DateTimeKind.Utc),
                    IsCurrent = true
                };
                context.AcademicYears.Add(academicYear);
                await context.SaveChangesAsync();
            }

            Semester? semester = await context.Semesters.FirstOrDefaultAsync(s => s.Name == "Fall 2026");
            if (semester == null)
            {
                semester = new Semester
                {
                    AcademicYearId = academicYear.Id,
                    SemesterNumber = 1,
                    Name = "Fall 2026",
                    StartDate = new DateTime(2026, 8, 15, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
                    IsCurrent = true
                };
                context.Semesters.Add(semester);
                await context.SaveChangesAsync();
            }

            RegistrationPeriod? regPeriod = await context.RegistrationPeriods.FirstOrDefaultAsync(rp => rp.SemesterId == semester.Id);
            if (regPeriod == null)
            {
                regPeriod = new RegistrationPeriod
                {
                    SemesterId = semester.Id,
                    Name = "Fall 2026 Regular Registration Window",
                    StartDate = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2027, 2, 28, 0, 0, 0, DateTimeKind.Utc), // Open for testing
                    AddDropDeadline = new DateTime(2027, 1, 31, 0, 0, 0, DateTimeKind.Utc),
                    WithdrawalDeadline = new DateTime(2027, 2, 28, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                };
                context.RegistrationPeriods.Add(regPeriod);
                await context.SaveChangesAsync();
            }

            // 3. Seed Departments (All 6 core faculty pavilions from campus master plan + business)
            var allDepts = new List<Department>
            {
                new Department
                {
                    Code = "CSE",
                    Name = "School of Technology & Artificial Intelligence",
                    Description = "Pioneering the frontiers of computation, algorithms, neural networks, machine intelligence, cybersecurity, and distributed software systems.",
                    CoordinatorName = "Dr. Alan Turing",
                    CoordinatorEmail = "coordinator.cs@sunshine.edu",
                    Building = "Technology Complex — Pavilion Ring E",
                    ImagePath = "/images/dept-technology.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "ENG",
                    Name = "Faculty of Engineering & Built Systems",
                    Description = "Leading research across mechanical engineering, civil & structural infrastructure, electrical & electronics systems, and chemical process engineering.",
                    CoordinatorName = "Dr. Margaret Hamilton",
                    CoordinatorEmail = "coordinator.eng@sunshine.edu",
                    Building = "Engineering Pavilion — Ring A",
                    ImagePath = "/images/dept-engineering.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "AERO",
                    Name = "School of Aerospace Sciences",
                    Description = "Pushing boundaries in aerodynamics, spacecraft design, satellite integration, flight propulsion systems, and orbital exploration avionics.",
                    CoordinatorName = "Dr. Robert Goddard",
                    CoordinatorEmail = "coordinator.aero@sunshine.edu",
                    Building = "Aerospace Hangar & Research Pavilion — Ring F",
                    ImagePath = "/images/dept-aerospace.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "MED",
                    Name = "Faculty of Medical Sciences & Health",
                    Description = "World-class clinical simulation centers, anatomical laboratories, and advanced research in biomedical technologies and healthcare diagnostics.",
                    CoordinatorName = "Dr. Elizabeth Blackwell",
                    CoordinatorEmail = "coordinator.med@sunshine.edu",
                    Building = "Medical Sciences Pavilion — Ring B",
                    ImagePath = "/images/dept-medical.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "NANO",
                    Name = "School of Nanosciences & Advanced Materials",
                    Description = "Specialized cleanroom nanofabrication, quantum & 2D materials, nanoelectronics, nanomedicine, and molecular characterization.",
                    CoordinatorName = "Dr. Richard Feynman",
                    CoordinatorEmail = "coordinator.nano@sunshine.edu",
                    Building = "Nanosciences Research Dome — Ring D",
                    ImagePath = "/images/dept-nanosciences.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "HUM",
                    Name = "Faculty of Humanities & Social Sciences",
                    Description = "Fostering deep inquiry in philosophy & ethics, world civilizations, literature, political science & governance, sociology, and media studies.",
                    CoordinatorName = "Dr. Hannah Arendt",
                    CoordinatorEmail = "coordinator.hum@sunshine.edu",
                    Building = "Humanities Library & Amphitheater — Ring C",
                    ImagePath = "/images/dept-humanities.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "ECE",
                    Name = "Department of Electronics & Communication Engineering",
                    Description = "Advancing microelectronics, wireless communications, IoT systems, and embedded computing.",
                    CoordinatorName = "Dr. Claude Shannon",
                    CoordinatorEmail = "coordinator.ece@sunshine.edu",
                    Building = "Technology Complex — Pavilion Ring E",
                    ImagePath = "/images/dept-technology.png",
                    IsActive = true
                },
                new Department
                {
                    Code = "SSB",
                    Name = "Sun Shine School of Business & Management",
                    Description = "Developing visionary leaders in modern technology enterprise, data-driven finance, and strategy.",
                    CoordinatorName = "Dr. Peter Drucker",
                    CoordinatorEmail = "coordinator.biz@sunshine.edu",
                    Building = "Executive Management Tower",
                    ImagePath = "/images/dept-humanities.png",
                    IsActive = true
                }
            };

            foreach (var d in allDepts)
            {
                var existing = await context.Departments.FirstOrDefaultAsync(dept => dept.Code == d.Code);
                if (existing == null)
                {
                    context.Departments.Add(d);
                }
                else
                {
                    existing.ImagePath = d.ImagePath;
                    existing.Name = d.Name;
                    existing.Building = d.Building;
                    existing.Description = d.Description;
                }
            }
            await context.SaveChangesAsync();

            var cseDept = await context.Departments.FirstAsync(d => d.Code == "CSE");
            var eceDept = await context.Departments.FirstAsync(d => d.Code == "ECE");
            var ssbDept = await context.Departments.FirstAsync(d => d.Code == "SSB");

            // 4. Seed Programmes
            if (!await context.Programmes.AnyAsync())
            {
                var programmes = new List<Programme>
                {
                    new Programme
                    {
                        Code = "BTECH-CS",
                        Name = "B.Tech in Computer Science & Artificial Intelligence",
                        DegreeType = DegreeType.Undergraduate,
                        DepartmentId = cseDept.Id,
                        DurationYears = 4,
                        TotalSemesters = 8,
                        CreditRequirement = 130,
                        MinCreditsPerSemester = 12m,
                        MaxCreditsPerSemester = 18m,
                        Description = "Comprehensive undergraduate curriculum covering data structures, full-stack enterprise systems, neural networks, and distributed architecture.",
                        EligibilityCriteria = "10+2 with Physics, Mathematics, and Chemistry with minimum 75% marks.",
                        CareerOpportunities = "AI Research Scientist, Cloud Solutions Architect, Full-Stack Engineer, Machine Learning Specialist."
                    },
                    new Programme
                    {
                        Code = "BTECH-ECE",
                        Name = "B.Tech in Electronics & VLSI Systems",
                        DegreeType = DegreeType.Undergraduate,
                        DepartmentId = eceDept.Id,
                        DurationYears = 4,
                        TotalSemesters = 8,
                        CreditRequirement = 128,
                        MinCreditsPerSemester = 12m,
                        MaxCreditsPerSemester = 18m,
                        Description = "Focused on silicon design, embedded systems, signal processing, and telecommunication networks.",
                        EligibilityCriteria = "10+2 with Physics, Mathematics, and Chemistry with minimum 70% marks.",
                        CareerOpportunities = "VLSI Design Engineer, Embedded Firmware Developer, Communications Specialist."
                    },
                    new Programme
                    {
                        Code = "MSC-DS",
                        Name = "M.Sc in Data Science & Machine Learning",
                        DegreeType = DegreeType.Postgraduate,
                        DepartmentId = cseDept.Id,
                        DurationYears = 2,
                        TotalSemesters = 4,
                        CreditRequirement = 64,
                        MinCreditsPerSemester = 12m,
                        MaxCreditsPerSemester = 18m,
                        Description = "Advanced postgraduate program focusing on big data pipelines, deep learning, statistical modeling, and predictive analytics.",
                        EligibilityCriteria = "Bachelor's degree in Computer Science, Engineering, or Mathematics with minimum 60% aggregate.",
                        CareerOpportunities = "Data Architect, Machine Learning Lead, Quantitative Analyst."
                    },
                    new Programme
                    {
                        Code = "MBA-TECH",
                        Name = "MBA in Technology Management & Digital Strategy",
                        DegreeType = DegreeType.Postgraduate,
                        DepartmentId = ssbDept.Id,
                        DurationYears = 2,
                        TotalSemesters = 4,
                        CreditRequirement = 68,
                        MinCreditsPerSemester = 12m,
                        MaxCreditsPerSemester = 18m,
                        Description = "Integrating modern enterprise leadership, technological innovation, finance, and organizational analytics.",
                        EligibilityCriteria = "Bachelor's degree in any discipline with valid CAT/GMAT/SSU entrance score.",
                        CareerOpportunities = "Product Manager, Tech Consultant, Director of Digital Transformation."
                    }
                };

                context.Programmes.AddRange(programmes);
                await context.SaveChangesAsync();
            }

            var engDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "ENG");
            var aeroDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "AERO");
            var medDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "MED");
            var nanoDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "NANO");
            var humDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "HUM");

            var additionalProgs = new List<Programme>();
            if (engDept != null && !await context.Programmes.AnyAsync(p => p.Code == "BTECH-ENG"))
            {
                additionalProgs.Add(new Programme
                {
                    Code = "BTECH-ENG",
                    Name = "B.Tech in Integrated Mechanical & Robotics Engineering",
                    DegreeType = DegreeType.Undergraduate,
                    DepartmentId = engDept.Id,
                    DurationYears = 4,
                    TotalSemesters = 8,
                    CreditRequirement = 132,
                    MinCreditsPerSemester = 12m,
                    MaxCreditsPerSemester = 18m,
                    Description = "Comprehensive engineering degree uniting mechanical design, additive manufacturing, industrial robotics, and smart chemical systems.",
                    EligibilityCriteria = "10+2 with Physics, Mathematics, Chemistry with 70% aggregate.",
                    CareerOpportunities = "Robotics Engineer, Automation Architect, Mechanical Systems Specialist."
                });
            }
            if (aeroDept != null && !await context.Programmes.AnyAsync(p => p.Code == "BTECH-AERO"))
            {
                additionalProgs.Add(new Programme
                {
                    Code = "BTECH-AERO",
                    Name = "B.Tech in Aerospace Sciences & Spacecraft Design",
                    DegreeType = DegreeType.Undergraduate,
                    DepartmentId = aeroDept.Id,
                    DurationYears = 4,
                    TotalSemesters = 8,
                    CreditRequirement = 136,
                    MinCreditsPerSemester = 12m,
                    MaxCreditsPerSemester = 18m,
                    Description = "Specialized curriculum in supersonic aerodynamics, orbital flight mechanics, jet propulsion, and satellite systems.",
                    EligibilityCriteria = "10+2 with Physics and Mathematics with minimum 75% marks.",
                    CareerOpportunities = "Aerospace Engineer, Satellite Flight Controller, Propulsion Systems Lead."
                });
            }
            if (medDept != null && !await context.Programmes.AnyAsync(p => p.Code == "BSC-MED"))
            {
                additionalProgs.Add(new Programme
                {
                    Code = "BSC-MED",
                    Name = "B.Sc in Biomedical Sciences & Clinical Diagnostics",
                    DegreeType = DegreeType.Undergraduate,
                    DepartmentId = medDept.Id,
                    DurationYears = 3,
                    TotalSemesters = 6,
                    CreditRequirement = 96,
                    MinCreditsPerSemester = 12m,
                    MaxCreditsPerSemester = 18m,
                    Description = "Advanced biomedical program utilizing high-fidelity simulation labs, anatomical science, and clinical diagnostics.",
                    EligibilityCriteria = "10+2 with Biology, Chemistry, and Physics.",
                    CareerOpportunities = "Biomedical Scientist, Clinical Trial Specialist, Healthcare Diagnostics Technologist."
                });
            }
            if (nanoDept != null && !await context.Programmes.AnyAsync(p => p.Code == "MSC-NANO"))
            {
                additionalProgs.Add(new Programme
                {
                    Code = "MSC-NANO",
                    Name = "M.Sc in Nanosciences & Quantum Materials",
                    DegreeType = DegreeType.Postgraduate,
                    DepartmentId = nanoDept.Id,
                    DurationYears = 2,
                    TotalSemesters = 4,
                    CreditRequirement = 64,
                    MinCreditsPerSemester = 12m,
                    MaxCreditsPerSemester = 18m,
                    Description = "Cutting-edge postgraduate research in cleanroom fabrication, graphene and 2D materials, and nanoelectronics.",
                    EligibilityCriteria = "B.Sc/B.Tech in Physics, Chemistry, Material Science or Electrical Engineering.",
                    CareerOpportunities = "Nanotech Research Scientist, Semiconductor Fabricator, Quantum Hardware Engineer."
                });
            }
            if (humDept != null && !await context.Programmes.AnyAsync(p => p.Code == "BA-HUM"))
            {
                additionalProgs.Add(new Programme
                {
                    Code = "BA-HUM",
                    Name = "B.A. in Digital Humanities, Ethics & Global Governance",
                    DegreeType = DegreeType.Undergraduate,
                    DepartmentId = humDept.Id,
                    DurationYears = 3,
                    TotalSemesters = 6,
                    CreditRequirement = 90,
                    MinCreditsPerSemester = 12m,
                    MaxCreditsPerSemester = 18m,
                    Description = "Interdisciplinary studies bridging digital ethics, philosophy, historical civilizations, public policy, and media cultures.",
                    EligibilityCriteria = "10+2 in any stream with minimum 60% aggregate.",
                    CareerOpportunities = "Public Policy Analyst, Technology Ethicist, Communications Director."
                });
            }

            if (additionalProgs.Any())
            {
                context.Programmes.AddRange(additionalProgs);
                await context.SaveChangesAsync();
            }

            var csProg = await context.Programmes.FirstAsync(p => p.Code == "BTECH-CS");

            // 5. Seed Fee Structures
            if (!await context.FeeStructures.AnyAsync())
            {
                context.FeeStructures.AddRange(
                    new FeeStructure { ProgrammeId = csProg.Id, SemesterNumber = 1, TuitionFee = 55000m, ExamFee = 3500m, StudentServicesFee = 2500m, LaboratoryFee = 6000m },
                    new FeeStructure { ProgrammeId = csProg.Id, SemesterNumber = 2, TuitionFee = 55000m, ExamFee = 3500m, StudentServicesFee = 2500m, LaboratoryFee = 6000m },
                    new FeeStructure { ProgrammeId = csProg.Id, SemesterNumber = 3, TuitionFee = 55000m, ExamFee = 3500m, StudentServicesFee = 2500m, LaboratoryFee = 6000m }
                );
                await context.SaveChangesAsync();
            }

            // 6. Seed Courses
            if (!await context.Courses.AnyAsync())
            {
                var courses = new List<Course>
                {
                    new Course { Code = "CS101", Title = "Introduction to Programming & Logic", Description = "Fundamental algorithms, variables, control flow, functions, and structured problem solving.", Credits = 3, DepartmentId = cseDept.Id, TargetSemester = 1, Category = CourseCategory.Core, Type = CourseType.Lecture },
                    new Course { Code = "CS102", Title = "Object-Oriented Programming with C#", Description = "In-depth OOP concepts: Classes, Inheritance, Abstraction, Interfaces, Polymorphism, and Collections.", Credits = 4, DepartmentId = cseDept.Id, TargetSemester = 1, Category = CourseCategory.Core, Type = CourseType.Lecture },
                    new Course { Code = "CS201", Title = "Data Structures & Algorithm Design", Description = "Linear and non-linear data structures, trees, graphs, sorting, searching, and complexity analysis.", Credits = 4, DepartmentId = cseDept.Id, TargetSemester = 2, Category = CourseCategory.Core, Type = CourseType.Lecture },
                    new Course { Code = "CS202", Title = "Database Management Systems", Description = "Relational algebra, SQL, normal forms, transaction ACID properties, indexing, and EF Core integration.", Credits = 3, DepartmentId = cseDept.Id, TargetSemester = 2, Category = CourseCategory.Core, Type = CourseType.Lecture },
                    new Course { Code = "CS301", Title = "Web Application Architecture & ASP.NET Core", Description = "Clean architecture, MVC design pattern, dependency injection, REST APIs, and front-end integration.", Credits = 4, DepartmentId = cseDept.Id, TargetSemester = 3, Category = CourseCategory.Core, Type = CourseType.Lecture },
                    new Course { Code = "CS302", Title = "Artificial Intelligence & Neural Networks", Description = "Heuristic search, knowledge representation, supervised learning, and deep neural models.", Credits = 3, DepartmentId = cseDept.Id, TargetSemester = 3, Category = CourseCategory.Elective, Type = CourseType.Lecture },
                    new Course { Code = "CS303", Title = "Operating Systems & Concurrency", Description = "Process scheduling, thread synchronization, memory virtualization, and file systems.", Credits = 3, DepartmentId = cseDept.Id, TargetSemester = 3, Category = CourseCategory.Core, Type = CourseType.Lecture },
                    new Course { Code = "MAT101", Title = "Calculus & Linear Algebra for Computing", Description = "Matrix operations, eigenvalues, multivariable calculus, and optimization fundamentals.", Credits = 3, DepartmentId = cseDept.Id, TargetSemester = 1, Category = CourseCategory.UniversityRequired, Type = CourseType.Lecture },
                    new Course { Code = "ENG101", Title = "Professional Academic Communication", Description = "Technical writing, academic presentations, research reporting, and interpersonal skills.", Credits = 2, DepartmentId = cseDept.Id, TargetSemester = 1, Category = CourseCategory.GeneralEducation, Type = CourseType.Seminar }
                };

                context.Courses.AddRange(courses);
                await context.SaveChangesAsync();

                // Seed Prerequisites
                var cs102 = await context.Courses.FirstAsync(c => c.Code == "CS102");
                var cs201 = await context.Courses.FirstAsync(c => c.Code == "CS201");
                var cs301 = await context.Courses.FirstAsync(c => c.Code == "CS301");
                var cs302 = await context.Courses.FirstAsync(c => c.Code == "CS302");

                context.CoursePrerequisites.AddRange(
                    new CoursePrerequisite { CourseId = cs201.Id, PrerequisiteCourseId = cs102.Id, MinimumGradeRequired = 2.0m },
                    new CoursePrerequisite { CourseId = cs301.Id, PrerequisiteCourseId = cs201.Id, MinimumGradeRequired = 2.0m },
                    new CoursePrerequisite { CourseId = cs302.Id, PrerequisiteCourseId = cs201.Id, MinimumGradeRequired = 2.0m }
                );
                await context.SaveChangesAsync();
            }

            // 7. Seed Staff (Faculty, Advisors, Administrators)
            // Academic Advisor: Dr. Alan Turing
            var advisorUser = await userManager.FindByEmailAsync("advisor.cs@sunshine.edu");
            AcademicAdvisor? advisorEntity = null;
            if (advisorUser == null)
            {
                advisorUser = new ApplicationUser
                {
                    UserName = "advisor.cs@sunshine.edu",
                    Email = "advisor.cs@sunshine.edu",
                    FullName = "Dr. Alan Turing",
                    UserRole = "AcademicAdvisor",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(advisorUser, "Advisor@SSU2026!");
                await userManager.AddToRoleAsync(advisorUser, "AcademicAdvisor");

                advisorEntity = new AcademicAdvisor
                {
                    UserId = advisorUser.Id,
                    FullName = "Dr. Alan Turing",
                    Email = "advisor.cs@sunshine.edu",
                    PhoneNumber = "+91 98765 43210",
                    Address = "Solaris Faculty Quarters, Block A, Room 12",
                    DepartmentId = cseDept.Id,
                    Designation = "Professor & Head of Academic Advising",
                    FacultyNumber = "SSU-FAC-001",
                    AdvisorNumber = "SSU-ADV-001",
                    AssignedDepartmentId = cseDept.Id,
                    Specialization = "Theoretical Computation & Artificial Intelligence",
                    OfficeLocation = "Solaris Hall, Office 404",
                    OfficeHours = "Mon-Thu 2:00 PM - 4:00 PM"
                };
                context.AcademicAdvisors.Add(advisorEntity);
                await context.SaveChangesAsync();

                advisorUser.PersonId = advisorEntity.Id;
                await userManager.UpdateAsync(advisorUser);
            }
            else
            {
                advisorEntity = await context.AcademicAdvisors.FirstOrDefaultAsync(a => a.Email == "advisor.cs@sunshine.edu");
            }

            // Faculty: Prof. Grace Hopper
            var facultyUser = await userManager.FindByEmailAsync("faculty.cs@sunshine.edu");
            Faculty? facultyEntity = null;
            if (facultyUser == null)
            {
                facultyUser = new ApplicationUser
                {
                    UserName = "faculty.cs@sunshine.edu",
                    Email = "faculty.cs@sunshine.edu",
                    FullName = "Prof. Grace Hopper",
                    UserRole = "Faculty",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(facultyUser, "Faculty@SSU2026!");
                await userManager.AddToRoleAsync(facultyUser, "Faculty");

                facultyEntity = new Faculty
                {
                    UserId = facultyUser.Id,
                    FullName = "Prof. Grace Hopper",
                    Email = "faculty.cs@sunshine.edu",
                    PhoneNumber = "+91 98765 43211",
                    Address = "Solaris Faculty Quarters, Block B, Room 05",
                    DepartmentId = cseDept.Id,
                    Designation = "Senior Professor",
                    FacultyNumber = "SSU-FAC-002",
                    Specialization = "Compiler Construction & High-Level Languages",
                    OfficeLocation = "Solaris Hall, Office 408"
                };
                context.Faculties.Add(facultyEntity);
                await context.SaveChangesAsync();

                facultyUser.PersonId = facultyEntity.Id;
                await userManager.UpdateAsync(facultyUser);
            }
            else
            {
                facultyEntity = await context.Faculties.FirstOrDefaultAsync(f => f.Email == "faculty.cs@sunshine.edu");
            }

            // System Administrator
            var adminUser = await userManager.FindByEmailAsync("admin@sunshine.edu");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@sunshine.edu",
                    Email = "admin@sunshine.edu",
                    FullName = "Sun Shine University Super Administrator",
                    UserRole = "SystemAdministrator",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin@SSU2026!");
                await userManager.AddToRoleAsync(adminUser, "SystemAdministrator");

                var adminEntity = new Administrator
                {
                    UserId = adminUser.Id,
                    FullName = "SSU Central Administrator",
                    Email = "admin@sunshine.edu",
                    PhoneNumber = "+91 98765 00000",
                    Address = "SSU Administration Building, Suite 100",
                    EmployeeNumber = "SSU-ADM-001",
                    AdministrativeDepartment = "Office of Information Technology & University Governance",
                    AdminLevel = "System Administrator"
                };
                context.Administrators.Add(adminEntity);
                await context.SaveChangesAsync();

                adminUser.PersonId = adminEntity.Id;
                await userManager.UpdateAsync(adminUser);
            }

            // Registrar
            var registrarUser = await userManager.FindByEmailAsync("registrar@sunshine.edu");
            if (registrarUser == null)
            {
                registrarUser = new ApplicationUser
                {
                    UserName = "registrar@sunshine.edu",
                    Email = "registrar@sunshine.edu",
                    FullName = "Dr. Margaret Hamilton",
                    UserRole = "Registrar",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(registrarUser, "Registrar@SSU2026!");
                await userManager.AddToRoleAsync(registrarUser, "Registrar");

                var regEntity = new Administrator
                {
                    UserId = registrarUser.Id,
                    FullName = "Dr. Margaret Hamilton",
                    Email = "registrar@sunshine.edu",
                    PhoneNumber = "+91 98765 11111",
                    Address = "Academic Affairs Office, Suite 204",
                    EmployeeNumber = "SSU-REG-001",
                    AdministrativeDepartment = "Office of Academic Registrar",
                    AdminLevel = "Registrar"
                };
                context.Administrators.Add(regEntity);
                await context.SaveChangesAsync();

                registrarUser.PersonId = regEntity.Id;
                await userManager.UpdateAsync(registrarUser);
            }

            // Finance Officer
            var financeUser = await userManager.FindByEmailAsync("finance@sunshine.edu");
            if (financeUser == null)
            {
                financeUser = new ApplicationUser
                {
                    UserName = "finance@sunshine.edu",
                    Email = "finance@sunshine.edu",
                    FullName = "Mr. Warren Buffett",
                    UserRole = "FinanceOfficer",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(financeUser, "Finance@SSU2026!");
                await userManager.AddToRoleAsync(financeUser, "FinanceOfficer");

                var finEntity = new Administrator
                {
                    UserId = financeUser.Id,
                    FullName = "Mr. Warren Buffett",
                    Email = "finance@sunshine.edu",
                    PhoneNumber = "+91 98765 22222",
                    Address = "University Bursar & Finance Wing",
                    EmployeeNumber = "SSU-FIN-001",
                    AdministrativeDepartment = "Office of Finance & Student Accounts",
                    AdminLevel = "Finance Officer"
                };
                context.Administrators.Add(finEntity);
                await context.SaveChangesAsync();

                financeUser.PersonId = finEntity.Id;
                await userManager.UpdateAsync(financeUser);
            }

            // 8. Seed Course Offerings for Fall 2026
            if (!await context.CourseOfferings.AnyAsync())
            {
                var cs101 = await context.Courses.FirstAsync(c => c.Code == "CS101");
                var cs102 = await context.Courses.FirstAsync(c => c.Code == "CS102");
                var cs201 = await context.Courses.FirstAsync(c => c.Code == "CS201");
                var cs202 = await context.Courses.FirstAsync(c => c.Code == "CS202");
                var cs301 = await context.Courses.FirstAsync(c => c.Code == "CS301");
                var cs302 = await context.Courses.FirstAsync(c => c.Code == "CS302");
                var cs303 = await context.Courses.FirstAsync(c => c.Code == "CS303");
                var mat101 = await context.Courses.FirstAsync(c => c.Code == "MAT101");
                var eng101 = await context.Courses.FirstAsync(c => c.Code == "ENG101");

                var offerings = new List<CourseOffering>
                {
                    new CourseOffering
                    {
                        CourseId = cs301.Id,
                        SemesterId = semester.Id,
                        FacultyId = facultyEntity?.Id,
                        SectionCode = "SEC-A1",
                        Capacity = 45,
                        EnrolledCount = 28,
                        WaitlistCapacity = 15,
                        Classroom = "Auditorium Ring Alpha",
                        Building = "Solaris Tech Complex",
                        ScheduleDays = "Mon,Wed,Fri",
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(10, 15, 0),
                        IsOpenForRegistration = true
                    },
                    new CourseOffering
                    {
                        CourseId = cs302.Id,
                        SemesterId = semester.Id,
                        FacultyId = advisorEntity?.Id,
                        SectionCode = "SEC-A2",
                        Capacity = 40,
                        EnrolledCount = 35,
                        WaitlistCapacity = 10,
                        Classroom = "Lab 402 - Machine Intelligence",
                        Building = "Solaris Tech Complex",
                        ScheduleDays = "Tue,Thu",
                        StartTime = new TimeSpan(10, 30, 0),
                        EndTime = new TimeSpan(12, 0, 0),
                        IsOpenForRegistration = true
                    },
                    new CourseOffering
                    {
                        CourseId = cs303.Id,
                        SemesterId = semester.Id,
                        FacultyId = facultyEntity?.Id,
                        SectionCode = "SEC-A3",
                        Capacity = 40,
                        EnrolledCount = 20,
                        WaitlistCapacity = 10,
                        Classroom = "Hall 201 - Systems Laboratory",
                        Building = "Solaris Tech Complex",
                        ScheduleDays = "Mon,Wed",
                        StartTime = new TimeSpan(14, 0, 0),
                        EndTime = new TimeSpan(15, 30, 0),
                        IsOpenForRegistration = true
                    },
                    new CourseOffering
                    {
                        CourseId = cs202.Id,
                        SemesterId = semester.Id,
                        FacultyId = facultyEntity?.Id,
                        SectionCode = "SEC-B1",
                        Capacity = 50,
                        EnrolledCount = 42,
                        WaitlistCapacity = 15,
                        Classroom = "Hall 105",
                        Building = "Solaris Tech Complex",
                        ScheduleDays = "Tue,Thu",
                        StartTime = new TimeSpan(14, 0, 0),
                        EndTime = new TimeSpan(15, 30, 0),
                        IsOpenForRegistration = true
                    },
                    new CourseOffering
                    {
                        CourseId = eng101.Id,
                        SemesterId = semester.Id,
                        FacultyId = advisorEntity?.Id,
                        SectionCode = "SEC-GEN",
                        Capacity = 60,
                        EnrolledCount = 30,
                        WaitlistCapacity = 20,
                        Classroom = "Humanities Amphitheatre",
                        Building = "Central Academic Pavilion",
                        ScheduleDays = "Fri",
                        StartTime = new TimeSpan(11, 0, 0),
                        EndTime = new TimeSpan(13, 0, 0),
                        IsOpenForRegistration = true
                    }
                };

                context.CourseOfferings.AddRange(offerings);
                await context.SaveChangesAsync();
            }

            // 9. Seed Demonstration Students
            // Student 1: Shubham Sharma (CS-2026-001, Semester 3, passed CS101, CS102, CS201)
            var studentUser1 = await userManager.FindByEmailAsync("student1@sunshine.edu");
            Student? student1 = null;
            if (studentUser1 == null)
            {
                studentUser1 = new ApplicationUser
                {
                    UserName = "student1@sunshine.edu",
                    Email = "student1@sunshine.edu",
                    FullName = "Shubham Sharma",
                    UserRole = "Student",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(studentUser1, "Student@SSU2026!");
                await userManager.AddToRoleAsync(studentUser1, "Student");

                student1 = new Student
                {
                    UserId = studentUser1.Id,
                    FullName = "Shubham Sharma",
                    Email = "student1@sunshine.edu",
                    PhoneNumber = "+91 99887 76655",
                    Address = "Solaris Student Residence Hall 3, Room 314",
                    StudentNumber = "SSU-2026-001",
                    ProgrammeId = csProg.Id,
                    DepartmentId = cseDept.Id,
                    CurrentSemester = 3,
                    AdmissionYear = 2025,
                    StudentStatus = StudentStatus.Active,
                    CGPA = 3.85m,
                    EarnedCredits = 42,
                    AcademicAdvisorId = advisorEntity?.Id,
                    GuardianName = "Rajesh Sharma",
                    GuardianPhone = "+91 99887 76600",
                    EmergencyContact = "+91 99887 76600"
                };
                context.Students.Add(student1);
                await context.SaveChangesAsync();

                studentUser1.PersonId = student1.Id;
                await userManager.UpdateAsync(studentUser1);

                // Add Passed Academic History for Shubham Sharma (passed CS101, CS102, CS201)
                var cs101 = await context.Courses.FirstAsync(c => c.Code == "CS101");
                var cs102 = await context.Courses.FirstAsync(c => c.Code == "CS102");
                var cs201 = await context.Courses.FirstAsync(c => c.Code == "CS201");
                var mat101 = await context.Courses.FirstAsync(c => c.Code == "MAT101");

                context.StudentAcademicRecords.AddRange(
                    new StudentAcademicRecord { StudentId = student1.Id, CourseId = cs101.Id, SemesterId = semester.Id, SemesterNumber = 1, CreditsEarned = 3, Marks = 92m, LetterGrade = "A+", GradePoints = 4.0m, IsPassed = true },
                    new StudentAcademicRecord { StudentId = student1.Id, CourseId = cs102.Id, SemesterId = semester.Id, SemesterNumber = 1, CreditsEarned = 4, Marks = 88m, LetterGrade = "A", GradePoints = 4.0m, IsPassed = true },
                    new StudentAcademicRecord { StudentId = student1.Id, CourseId = mat101.Id, SemesterId = semester.Id, SemesterNumber = 1, CreditsEarned = 3, Marks = 85m, LetterGrade = "A", GradePoints = 3.7m, IsPassed = true },
                    new StudentAcademicRecord { StudentId = student1.Id, CourseId = cs201.Id, SemesterId = semester.Id, SemesterNumber = 2, CreditsEarned = 4, Marks = 90m, LetterGrade = "A+", GradePoints = 4.0m, IsPassed = true }
                );

                // Seed Invoice for Shubham Sharma
                var invoice = new StudentInvoice
                {
                    StudentId = student1.Id,
                    SemesterId = semester.Id,
                    InvoiceNumber = "SSU-INV-2026-F-001",
                    TotalAmount = 67000m,
                    PaidAmount = 67000m, // Paid!
                    DueDate = new DateTime(2026, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    Status = InvoiceStatus.Paid
                };
                context.StudentInvoices.Add(invoice);
                await context.SaveChangesAsync();

                context.PaymentRecords.Add(new PaymentRecord
                {
                    StudentInvoiceId = invoice.Id,
                    TransactionReference = "TXN-SSU-SANDBOX-782194",
                    Amount = 67000m,
                    PaymentMethod = "Net Banking / UPI (Sandbox Gateway)",
                    Status = PaymentStatus.Successful,
                    PaymentDate = DateTime.UtcNow.AddDays(-10),
                    Notes = "Semester 3 Tuition & Laboratory Fee Cleared"
                });
                await context.SaveChangesAsync();
            }

            // Student 2: Maya Lin (CS-2026-002, Semester 1 Freshman)
            var studentUser2 = await userManager.FindByEmailAsync("student2@sunshine.edu");
            if (studentUser2 == null)
            {
                studentUser2 = new ApplicationUser
                {
                    UserName = "student2@sunshine.edu",
                    Email = "student2@sunshine.edu",
                    FullName = "Maya Lin",
                    UserRole = "Student",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(studentUser2, "Student@SSU2026!");
                await userManager.AddToRoleAsync(studentUser2, "Student");

                var student2 = new Student
                {
                    UserId = studentUser2.Id,
                    FullName = "Maya Lin",
                    Email = "student2@sunshine.edu",
                    PhoneNumber = "+91 99887 11223",
                    Address = "Solaris Student Residence Hall 1, Room 102",
                    StudentNumber = "SSU-2026-002",
                    ProgrammeId = csProg.Id,
                    DepartmentId = cseDept.Id,
                    CurrentSemester = 1,
                    AdmissionYear = 2026,
                    StudentStatus = StudentStatus.Active,
                    CGPA = 0.00m,
                    EarnedCredits = 0,
                    AcademicAdvisorId = advisorEntity?.Id,
                    GuardianName = "David Lin",
                    GuardianPhone = "+91 99887 11200",
                    EmergencyContact = "+91 99887 11200"
                };
                context.Students.Add(student2);
                await context.SaveChangesAsync();

                studentUser2.PersonId = student2.Id;
                await userManager.UpdateAsync(studentUser2);

                // Unpaid invoice for Maya Lin to demonstrate fee hold workflow!
                context.StudentInvoices.Add(new StudentInvoice
                {
                    StudentId = student2.Id,
                    SemesterId = semester.Id,
                    InvoiceNumber = "SSU-INV-2026-F-002",
                    TotalAmount = 67000m,
                    PaidAmount = 0m,
                    DueDate = new DateTime(2026, 9, 30, 0, 0, 0, DateTimeKind.Utc),
                    Status = InvoiceStatus.Unpaid
                });
                await context.SaveChangesAsync();
            }

            // 10. Seed Announcements
            if (!await context.Announcements.AnyAsync())
            {
                context.Announcements.AddRange(
                    new Announcement
                    {
                        Title = "Fall 2026 Course Registration Officially Open",
                        Content = "The academic registration portal is now open for all undergraduate and postgraduate students. Please review prerequisites and consult your designated academic advisor before submitting your pre-registration plan.",
                        Category = "Academic",
                        TargetRole = "All",
                        Priority = 1,
                        PublishedDate = DateTime.UtcNow.AddDays(-3)
                    },
                    new Announcement
                    {
                        Title = "SSU Solaris AI Research Symposium 2026",
                        Content = "Annual flagship research convention at the Solaris Academic Complex Auditorium featuring international keynote speakers in generative intelligence, robotics, and cyber-physical systems.",
                        Category = "Event",
                        TargetRole = "All",
                        Priority = 2,
                        PublishedDate = DateTime.UtcNow.AddDays(-1)
                    },
                    new Announcement
                    {
                        Title = "Important Fee Clearance Notice for Semester Registration",
                        Content = "Students are advised to clear any outstanding tuition invoices through the student finance portal to avoid administrative registration holds.",
                        Category = "Urgent",
                        TargetRole = "Student",
                        Priority = 1,
                        PublishedDate = DateTime.UtcNow.AddDays(-2)
                    }
                );
                await context.SaveChangesAsync();
            }

            // 11. Seed Sample Admission Application
            if (!await context.AdmissionApplications.AnyAsync())
            {
                context.AdmissionApplications.Add(new AdmissionApplication
                {
                    ApplicationNumber = "SSU-APP-2026-0001",
                    FullName = "Rohan Sharma",
                    Email = "rohan.sharma.app@gmail.com",
                    PhoneNumber = "+91 98112 34567",
                    DateOfBirth = new DateTime(2005, 6, 15),
                    Gender = "Male",
                    Nationality = "Indian",
                    Address = "42 Green Valley Road, New Delhi",
                    PreviousQualification = "Central Board of Secondary Education (CBSE 12th)",
                    PreviousInstitution = "Delhi Public School",
                    BoardOrUniversity = "CBSE",
                    PassingYear = 2026,
                    MarksOrCGPA = 94.50m,
                    EntranceExamDetails = "JEE Main Percentile: 98.6%",
                    ProgrammeId = csProg.Id,
                    PreferredIntake = "Fall 2026",
                    Status = ApplicationStatus.Submitted,
                    AdminReviewRemarks = "Exceptional academic background and entrance credentials."
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
