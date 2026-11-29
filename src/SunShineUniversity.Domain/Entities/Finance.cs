using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Common;
using SunShineUniversity.Domain.Enums;

namespace SunShineUniversity.Domain.Entities
{
    public class FeeStructure : BaseEntity
    {
        public int ProgrammeId { get; set; }
        public Programme? Programme { get; set; }

        public int SemesterNumber { get; set; } = 1;
        public decimal TuitionFee { get; set; } = 45000m;
        public decimal ExamFee { get; set; } = 3000m;
        public decimal StudentServicesFee { get; set; } = 2000m;
        public decimal LaboratoryFee { get; set; } = 5000m;
        public decimal TotalFee => TuitionFee + ExamFee + StudentServicesFee + LaboratoryFee;
    }

    public class StudentInvoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty; // e.g. SSU-INV-2026-001
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount => TotalAmount - PaidAmount;
        public DateTime DueDate { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;

        public ICollection<PaymentRecord> Payments { get; set; } = new List<PaymentRecord>();
    }

    public class PaymentRecord : BaseEntity
    {
        public string TransactionReference { get; set; } = string.Empty; // e.g. TXN-SSU-987654
        public int StudentInvoiceId { get; set; }
        public StudentInvoice? StudentInvoice { get; set; }

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Online Demonstration Gateway (Sandbox)";
        public PaymentStatus Status { get; set; } = PaymentStatus.Successful;
        public string Notes { get; set; } = "Academic Evaluation Sandbox Payment";
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}
