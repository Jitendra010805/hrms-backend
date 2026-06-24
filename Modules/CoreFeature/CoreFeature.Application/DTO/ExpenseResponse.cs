namespace CoreFeature.Application.DTO
{
    public class ExpenseItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public double Amount { get; set; }
        public string? Category { get; set; }
        public DateTime ClaimDate { get; set; }
        public string? ReceiptUrl { get; set; }
        public bool IsMileageClaim { get; set; }
        public double? MileageDistance { get; set; }
        public string? Status { get; set; }
        public string? RejectionReason { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }

    public class GetExpensesResponse
    {
        public List<ExpenseItem> Expenses { get; set; } = new();
    }

    public class CreateExpenseResponse
    {
        public string? ExpenseId { get; set; }
        public bool Success { get; set; }
    }

    public class ApproveExpenseResponse
    {
        public string? ExpenseId { get; set; }
        public string? Status { get; set; }
        public bool Success { get; set; }
    }
}
