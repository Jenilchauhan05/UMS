using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class FeeStructure
{
    public int FeeStructureId { get; set; }
    public string SemesterId { get; set; } = "";
    [MaxLength(150)] public string Title { get; set; } = "";
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsActive { get; set; } = true;
}

public class FeePayment
{
    [Key] public int PaymentId { get; set; }
    public string StudentId { get; set; } = "";
    public Student Student { get; set; } = null!;
    public int FeeStructureId { get; set; }
    public FeeStructure FeeStructure { get; set; } = null!;
    public decimal AmountPaid { get; set; }
    public DateOnly PaymentDate { get; set; }
    [MaxLength(20)] public string PaymentMode { get; set; } = "";
    [MaxLength(100)] public string? ReferenceNo { get; set; }
    [MaxLength(40)] public string ReceiptNumber { get; set; } = "";
    public int RecordedByUserId { get; set; }
    [MaxLength(500)] public string? Remarks { get; set; }
}
