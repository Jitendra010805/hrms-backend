using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- EX-01: Get Expenses ----------
    public class GetExpensesDto
    {
        public string? UserId { get; set; }
        public string? Status { get; set; }
        public string? Category { get; set; }
    }

    public class GetExpensesRequest : Request, IRequest<BaseResponsePagination<GetExpensesResponse>>
    {
        public GetExpensesDto? RequestParam { get; set; }
    }

    // ---------- EX-02: Create Expense Claim ----------
    public class CreateExpenseDto
    {
        public string? UserId { get; set; }
        public string? Title { get; set; }
        public double Amount { get; set; }
        public string? Category { get; set; } // "Travel", "Meals", "Equipment", "Other"
        public string? ReceiptUrl { get; set; }
        public bool IsMileageClaim { get; set; }
        public double? MileageDistance { get; set; }
    }

    public class CreateExpenseRequest : ExecutionRequest, IRequest<BaseResponse<CreateExpenseResponse>>
    {
        public CreateExpenseDto? RequestParam { get; set; }
    }

    // ---------- EX-03: Approve/Reject Expense (HR/Manager) ----------
    public class ApproveExpenseDto
    {
        public string? ExpenseId { get; set; }
        public string? Status { get; set; } // "Approved", "Rejected"
        public string? RejectionReason { get; set; }
        public string? ApprovedBy { get; set; }
    }

    public class ApproveExpenseRequest : ExecutionRequest, IRequest<BaseResponse<ApproveExpenseResponse>>
    {
        public ApproveExpenseDto? RequestParam { get; set; }
    }
}
