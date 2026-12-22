namespace UMS.DTOs;

public class CreateFeeStructureDTO
{
    public string SemesterId { get; set; } = "";
    public string Title { get; set; } = "";
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsActive { get; set; } = true;
}
public class UpdateFeeStructureDTO : CreateFeeStructureDTO { }
public record ResponseFeeStructureDTO(int FeeStructureId, string SemesterId, string Title, decimal Amount,
    DateOnly DueDate, bool IsActive);

public class CreateFeePaymentDTO
{
    public string StudentId { get; set; } = "";
    public int FeeStructureId { get; set; }
    public decimal AmountPaid { get; set; }
    public DateOnly PaymentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string PaymentMode { get; set; } = "";
    public string? ReferenceNo { get; set; }
    public string? Remarks { get; set; }
}
public record ResponseFeePaymentDTO(int PaymentId, string StudentId, string StudentName, int EnrollmentNo,
    int FeeStructureId, string Title, string SemesterId, decimal AmountPaid, DateOnly PaymentDate,
    string PaymentMode, string? ReferenceNo, string ReceiptNumber, int RecordedByUserId, string? Remarks);

public class FeeBalanceDTO
{
    public string StudentId { get; set; } = "";
    public string StudentName { get; set; } = "";
    public int EnrollmentNo { get; set; }
    public int FeeStructureId { get; set; }
    public string Title { get; set; } = "";
    public string SemesterId { get; set; } = "";
    public DateOnly DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Due => Amount - TotalPaid;
    public string Status => Due <= 0 ? "Paid" : DueDate < DateOnly.FromDateTime(DateTime.Today)
        ? "Overdue" : TotalPaid > 0 ? "Partial" : "Pending";
}

