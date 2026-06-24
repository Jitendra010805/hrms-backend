using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- PR-01: Get Payslips ----------
    public class GetPayslipsDto
    {
        public string? UserId { get; set; }
    }

    public class GetPayslipsRequest : Request, IRequest<BaseResponsePagination<GetPayslipsResponse>>
    {
        public GetPayslipsDto? RequestParam { get; set; }
    }

    // ---------- PR-02: Create Payslip (Admin only) ----------
    public class CreatePayslipDto
    {
        public string? UserId { get; set; }
        public DateTime PayPeriodStart { get; set; }
        public DateTime PayPeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        
        public double BaseSalary { get; set; }
        public double Allowances { get; set; }
        public double TaxDeductions { get; set; }
        
        // India localization fields
        public double ProvidentFund { get; set; }
        public double Hra { get; set; }

        // US localization fields
        public double SocialSecurity { get; set; }
        public double Medicare { get; set; }

        public string? Currency { get; set; } = "USD"; // "USD" | "INR"
        public string? Country { get; set; } = "US"; // "US" | "IN"
    }

    public class CreatePayslipRequest : ExecutionRequest, IRequest<BaseResponse<CreatePayslipResponse>>
    {
        public CreatePayslipDto? RequestParam { get; set; }
    }
}
