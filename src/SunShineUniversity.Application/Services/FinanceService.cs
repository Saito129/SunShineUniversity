using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Application.Services
{
    public class FinanceService : IFinanceService
    {
        private readonly IApplicationDbContext _context;

        public FinanceService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentInvoice>> GetStudentInvoicesAsync(int studentId)
        {
            return await _context.StudentInvoices
                .Include(i => i.Semester)
                .Include(i => i.Payments)
                .Where(i => i.StudentId == studentId)
                .OrderByDescending(i => i.DueDate)
                .ToListAsync();
        }

        public async Task<StudentInvoice?> GetInvoiceByIdAsync(int invoiceId)
        {
            return await _context.StudentInvoices
                .Include(i => i.Student)
                    .ThenInclude(s => s!.Programme)
                .Include(i => i.Semester)
                .Include(i => i.Payments)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);
        }

        public async Task<PaymentRecord> ProcessSandboxPaymentAsync(int invoiceId, decimal amount, string paymentMethod)
        {
            var invoice = await _context.StudentInvoices
                .Include(i => i.Student)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);

            if (invoice == null)
                throw new InvalidOperationException("Invoice not found.");

            var payment = new PaymentRecord
            {
                StudentInvoiceId = invoiceId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                PaymentDate = DateTime.UtcNow,
                Status = PaymentStatus.Successful,
                TransactionReference = $"TXN-SSU-SANDBOX-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                Notes = "Academic Evaluation Sandbox Payment Gateway Simulation"
            };

            _context.PaymentRecords.Add(payment);

            invoice.PaidAmount += amount;
            if (invoice.PaidAmount >= invoice.TotalAmount)
            {
                invoice.Status = InvoiceStatus.Paid;

                // Auto-resolve any financial holds
                var financialHolds = await _context.RegistrationHolds
                    .Where(rh => rh.StudentId == invoice.StudentId && rh.HoldType == HoldType.Financial && !rh.IsResolved)
                    .ToListAsync();

                foreach (var hold in financialHolds)
                {
                    hold.IsResolved = true;
                    hold.ResolvedAt = DateTime.UtcNow;
                    hold.ResolvedBy = "System (Automated Fee Clearance)";
                }
            }
            else if (invoice.PaidAmount > 0)
            {
                invoice.Status = InvoiceStatus.PartiallyPaid;
            }

            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<bool> HasFinancialHoldAsync(int studentId)
        {
            return await _context.RegistrationHolds
                .AnyAsync(rh => rh.StudentId == studentId && rh.HoldType == HoldType.Financial && !rh.IsResolved);
        }

        public async Task<bool> PlaceFinancialHoldAsync(int studentId, string reason, string placedBy)
        {
            var hold = new RegistrationHold
            {
                StudentId = studentId,
                HoldType = HoldType.Financial,
                Reason = reason,
                PlacedBy = placedBy,
                IsResolved = false
            };

            _context.RegistrationHolds.Add(hold);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ReleaseHoldAsync(int holdId, string resolvedBy)
        {
            var hold = await _context.RegistrationHolds.FindAsync(holdId);
            if (hold == null) return false;

            hold.IsResolved = true;
            hold.ResolvedAt = DateTime.UtcNow;
            hold.ResolvedBy = resolvedBy;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<StudentInvoice>> GetAllInvoicesAsync(InvoiceStatus? status = null)
        {
            var query = _context.StudentInvoices
                .Include(i => i.Student)
                .Include(i => i.Semester)
                .Include(i => i.Payments)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(i => i.Status == status.Value);

            return await query.OrderByDescending(i => i.CreatedAt).ToListAsync();
        }

        public async Task<List<FeeStructure>> GetFeeStructuresAsync()
        {
            return await _context.FeeStructures
                .Include(fs => fs.Programme)
                .OrderBy(fs => fs.Programme!.Name)
                .ThenBy(fs => fs.SemesterNumber)
                .ToListAsync();
        }
    }
}
