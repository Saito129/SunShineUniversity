using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.DTOs;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.DataStructures;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;
using SunShineUniversity.Domain.Rules;

namespace SunShineUniversity.Application.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IApplicationDbContext _context;
        private readonly IRegistrationRuleEngine _ruleEngine;
        private readonly INotificationService _notificationService;

        public RegistrationService(
            IApplicationDbContext context,
            IRegistrationRuleEngine ruleEngine,
            INotificationService notificationService)
        {
            _context = context;
            _ruleEngine = ruleEngine;
            _notificationService = notificationService;
        }

        public async Task<RegistrationValidationSummary> ValidateCourseSelectionAsync(int studentId, int semesterId, List<int> courseOfferingIds)
        {
            var student = await _context.Students
                .Include(s => s.Programme)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return new RegistrationValidationSummary
                {
                    Results = new List<RuleValidationResult> { RuleValidationResult.Failure("System", "Student record not found.") }
                };
            }

            var semester = await _context.Semesters.FirstOrDefaultAsync(s => s.Id == semesterId);
            var activePeriod = await _context.RegistrationPeriods.FirstOrDefaultAsync(rp => rp.SemesterId == semesterId && rp.IsActive);

            var offerings = await _context.CourseOfferings
                .Include(co => co.Course)
                    .ThenInclude(c => c!.Prerequisites)
                .Where(co => courseOfferingIds.Contains(co.Id))
                .ToListAsync();

            // MANDATORY OOP ARRAY USAGE:
            // Populate FixedCourseSelection in-memory component
            var arraySelection = new FixedCourseSelection();
            foreach (var offering in offerings)
            {
                arraySelection.Add(offering);
            }

            var passedHistory = await _context.StudentAcademicRecords
                .Where(sar => sar.StudentId == studentId && sar.IsPassed)
                .ToListAsync();

            var activeHolds = await _context.RegistrationHolds
                .Where(rh => rh.StudentId == studentId && !rh.IsResolved)
                .ToListAsync();

            var contextData = new RegistrationContext
            {
                Student = student,
                Semester = semester ?? new Semester { Name = "Current" },
                ActivePeriod = activePeriod,
                SelectedOfferings = arraySelection.GetSelectedCourses().ToList(),
                PassedCoursesHistory = passedHistory,
                ActiveHolds = activeHolds,
                MaxAllowedCredits = (int)(student.Programme?.MaxCreditsPerSemester ?? 18m),
                MinAllowedCredits = (int)(student.Programme?.MinCreditsPerSemester ?? 12m)
            };

            var summary = await _ruleEngine.EvaluateRulesAsync(contextData);
            summary.TotalCreditsCalculated = arraySelection.CalculateTotalCredits();
            return summary;
        }

        public async Task<StudentRegistration> SubmitPreRegistrationAsync(int studentId, int semesterId, List<int> courseOfferingIds)
        {
            // First run validations
            var validation = await ValidateCourseSelectionAsync(studentId, semesterId, courseOfferingIds);
            if (!validation.IsValid)
            {
                throw new InvalidOperationException($"Pre-registration cannot be submitted due to validation errors: {string.Join("; ", validation.Errors)}");
            }

            var student = await _context.Students
                .Include(s => s.AcademicAdvisor)
                .FirstAsync(s => s.Id == studentId);

            var existing = await _context.StudentRegistrations
                .Include(sr => sr.Items)
                .FirstOrDefaultAsync(sr => sr.StudentId == studentId && sr.SemesterId == semesterId);

            var offerings = await _context.CourseOfferings
                .Include(co => co.Course)
                .Where(co => courseOfferingIds.Contains(co.Id))
                .ToListAsync();

            int totalCredits = offerings.Sum(o => o.Course?.Credits ?? 0);

            if (existing == null)
            {
                existing = new StudentRegistration
                {
                    StudentId = studentId,
                    SemesterId = semesterId,
                    AdvisorId = student.AcademicAdvisorId,
                    Status = RegistrationStatus.SubmittedForApproval,
                    AdvisorApprovalStatus = ApprovalStatus.Pending,
                    TotalCredits = totalCredits,
                    ReferenceNumber = $"SSU-REG-{DateTime.UtcNow.Year}-{student.StudentNumber}-{new Random().Next(100, 999)}"
                };
                _context.StudentRegistrations.Add(existing);
                await _context.SaveChangesAsync();
            }
            else
            {
                existing.Status = RegistrationStatus.SubmittedForApproval;
                existing.AdvisorApprovalStatus = ApprovalStatus.Pending;
                existing.TotalCredits = totalCredits;
                existing.AdvisorComments = string.Empty;
                existing.Items.Clear();
            }

            foreach (var offering in offerings)
            {
                existing.Items.Add(new RegistrationItem
                {
                    StudentRegistrationId = existing.Id,
                    CourseOfferingId = offering.Id,
                    Status = RegistrationItemStatus.Registered
                });
            }

            await _context.SaveChangesAsync();

            // Notify Advisor
            if (student.AcademicAdvisor?.UserId != null)
            {
                await _notificationService.SendNotificationAsync(
                    student.AcademicAdvisor.UserId,
                    "New Pre-Registration Plan Submitted",
                    $"Student {student.FullName} ({student.StudentNumber}) has submitted a semester course registration plan with {totalCredits} credits for your review.",
                    "Info",
                    $"/Advisor/ReviewRegistration/{existing.Id}");
            }

            return existing;
        }

        public async Task<StudentRegistration?> GetCurrentRegistrationAsync(int studentId, int semesterId)
        {
            return await _context.StudentRegistrations
                .Include(sr => sr.Semester)
                .Include(sr => sr.Advisor)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Faculty)
                .Include(sr => sr.ChangeRequests)
                    .ThenInclude(cr => cr.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .FirstOrDefaultAsync(sr => sr.StudentId == studentId && sr.SemesterId == semesterId);
        }

        public async Task<StudentRegistration?> GetRegistrationByIdAsync(int id)
        {
            return await _context.StudentRegistrations
                .Include(sr => sr.Student)
                    .ThenInclude(s => s!.Programme)
                .Include(sr => sr.Student)
                    .ThenInclude(s => s!.Department)
                .Include(sr => sr.Semester)
                .Include(sr => sr.Advisor)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .Include(sr => sr.Items)
                    .ThenInclude(i => i.CourseOffering)
                        .ThenInclude(co => co!.Faculty)
                .Include(sr => sr.ChangeRequests)
                    .ThenInclude(cr => cr.CourseOffering)
                        .ThenInclude(co => co!.Course)
                .FirstOrDefaultAsync(sr => sr.Id == id);
        }

        public async Task<bool> FinalizeRegistrationAsync(int registrationId, bool declarationAccepted)
        {
            var reg = await _context.StudentRegistrations
                .Include(r => r.Student)
                .Include(r => r.Items)
                    .ThenInclude(i => i.CourseOffering)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (reg == null) return false;

            if (reg.AdvisorApprovalStatus != ApprovalStatus.Approved)
            {
                throw new InvalidOperationException("Registration cannot be finalized until your Academic Advisor has approved your course selection plan.");
            }

            // Check financial hold
            bool hasHold = await _context.RegistrationHolds.AnyAsync(h => h.StudentId == reg.StudentId && !h.IsResolved && h.HoldType == HoldType.Financial);
            if (hasHold)
            {
                throw new InvalidOperationException("Registration cannot be finalized due to an outstanding Financial Hold. Please clear your fee balance.");
            }

            reg.IsFinalized = true;
            reg.Status = RegistrationStatus.Confirmed;
            reg.FinalizedDate = DateTime.UtcNow;
            reg.StudentDeclarationAccepted = declarationAccepted;
            reg.FinancialClearancePassed = true;

            // Increment EnrolledCount on each CourseOffering
            foreach (var item in reg.Items)
            {
                if (item.CourseOffering != null)
                {
                    item.CourseOffering.EnrolledCount++;
                }
            }

            await _context.SaveChangesAsync();

            // Notify Student
            if (reg.Student?.UserId != null)
            {
                await _notificationService.SendNotificationAsync(
                    reg.Student.UserId,
                    "Official Registration Confirmed",
                    $"Your course registration ({reg.ReferenceNumber}) for this semester is officially confirmed. View and download your registration confirmation receipt.",
                    "Success",
                    $"/Student/RegistrationConfirmation/{reg.Id}");
            }

            return true;
        }

        public async Task<bool> RequestAddDropAsync(int registrationId, ChangeType type, int offeringId, int? replacementOfferingId, string reason)
        {
            var reg = await _context.StudentRegistrations
                .Include(r => r.Student)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (reg == null) return false;

            var req = new RegistrationChangeRequest
            {
                StudentRegistrationId = registrationId,
                ChangeType = type,
                CourseOfferingId = offeringId,
                ReplacementCourseOfferingId = replacementOfferingId,
                Reason = reason,
                Status = ApprovalStatus.Pending
            };

            _context.RegistrationChangeRequests.Add(req);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ProcessAddDropRequestAsync(int changeRequestId, bool isApproved, string reviewerComments, string reviewerName)
        {
            var req = await _context.RegistrationChangeRequests
                .Include(r => r.StudentRegistration)
                    .ThenInclude(sr => sr!.Items)
                .Include(r => r.CourseOffering)
                .FirstOrDefaultAsync(r => r.Id == changeRequestId);

            if (req == null) return false;

            req.Status = isApproved ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
            req.ReviewedBy = reviewerName;
            req.ReviewerComments = reviewerComments;
            req.ReviewedAt = DateTime.UtcNow;

            if (isApproved && req.StudentRegistration != null)
            {
                if (req.ChangeType == ChangeType.Drop || req.ChangeType == ChangeType.Withdraw)
                {
                    var item = req.StudentRegistration.Items.FirstOrDefault(i => i.CourseOfferingId == req.CourseOfferingId);
                    if (item != null)
                    {
                        item.Status = req.ChangeType == ChangeType.Drop ? RegistrationItemStatus.Dropped : RegistrationItemStatus.Withdrawn;
                        if (req.CourseOffering != null && req.CourseOffering.EnrolledCount > 0)
                        {
                            req.CourseOffering.EnrolledCount--;
                        }
                    }
                }
                else if (req.ChangeType == ChangeType.Add)
                {
                    req.StudentRegistration.Items.Add(new RegistrationItem
                    {
                        StudentRegistrationId = req.StudentRegistrationId,
                        CourseOfferingId = req.CourseOfferingId,
                        Status = RegistrationItemStatus.Registered
                    });
                    if (req.CourseOffering != null)
                    {
                        req.CourseOffering.EnrolledCount++;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<WaitlistEntry> JoinWaitlistAsync(int studentId, int offeringId)
        {
            var existing = await _context.WaitlistEntries
                .FirstOrDefaultAsync(w => w.StudentId == studentId && w.CourseOfferingId == offeringId && w.Status == "Waiting");

            if (existing != null) return existing;

            int currentCount = await _context.WaitlistEntries.CountAsync(w => w.CourseOfferingId == offeringId && w.Status == "Waiting");

            var entry = new WaitlistEntry
            {
                StudentId = studentId,
                CourseOfferingId = offeringId,
                Position = currentCount + 1,
                Status = "Waiting",
                JoinedAt = DateTime.UtcNow
            };

            _context.WaitlistEntries.Add(entry);

            var offering = await _context.CourseOfferings.FindAsync(offeringId);
            if (offering != null)
            {
                offering.WaitlistCount++;
            }

            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<List<WaitlistEntry>> GetStudentWaitlistAsync(int studentId)
        {
            return await _context.WaitlistEntries
                .Include(w => w.CourseOffering)
                    .ThenInclude(co => co!.Course)
                .Where(w => w.StudentId == studentId)
                .OrderBy(w => w.JoinedAt)
                .ToListAsync();
        }
    }
}
