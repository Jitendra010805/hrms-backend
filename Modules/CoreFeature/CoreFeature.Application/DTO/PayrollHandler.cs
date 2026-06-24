using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    // ---------- Get Payslips Handler ----------
    public class GetPayslipsHandler : IRequestHandler<GetPayslipsRequest, BaseResponsePagination<GetPayslipsResponse>>
    {
        private readonly IPayslipRepository _payslipRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetPayslipsHandler(IPayslipRepository payslipRepository, IEmployeeRepository employeeRepository)
        {
            _payslipRepository = payslipRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetPayslipsResponse>> Handle(GetPayslipsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var userId = request.RequestParam.UserId ?? "DEMO_USER_ID";
            var result = await _payslipRepository.GetPayslipsWithCountAsync(request);

            // Auto-seed mock payslips for the last 3 months if empty
            if (result.count == 0)
            {
                var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                var emp = employees.result.FirstOrDefault(e => e.Id == userId);
                var fullName = emp?.FullName ?? "Alex New Joiner";
                var country = emp?.Country ?? "US";

                var baseSalary = country == "IN" ? 80000.0 : 6500.0;
                var currency = country == "IN" ? "INR" : "USD";

                var seededPayslips = new List<Payslip>();
                var today = DateTime.UtcNow;

                for (int i = 3; i >= 1; i--)
                {
                    var payMonth = today.AddMonths(-i);
                    var payPeriodStart = new DateTime(payMonth.Year, payMonth.Month, 1);
                    var payPeriodEnd = payPeriodStart.AddMonths(1).AddDays(-1);
                    var payDate = new DateTime(payMonth.Year, payMonth.Month, 28);

                    double hra = country == "IN" ? baseSalary * 0.4 : 0.0;
                    double allowances = country == "IN" ? 15000.0 : 800.0;
                    double gross = baseSalary + hra + allowances;

                    double tax = country == "IN" ? gross * 0.12 : gross * 0.15;
                    double pf = country == "IN" ? baseSalary * 0.12 : 0.0;
                    double socSec = country == "US" ? gross * 0.062 : 0.0;
                    double medicare = country == "US" ? gross * 0.0145 : 0.0;

                    double deductions = tax + pf + socSec + medicare;
                    double net = gross - deductions;

                    var payslip = new Payslip
                    {
                        UserId = userId,
                        FullName = fullName,
                        PayPeriodStart = payPeriodStart,
                        PayPeriodEnd = payPeriodEnd,
                        PayDate = payDate,
                        Currency = currency,
                        Country = country,
                        BaseSalary = baseSalary,
                        Hra = hra,
                        Allowances = allowances,
                        TaxDeductions = tax,
                        ProvidentFund = pf,
                        SocialSecurity = socSec,
                        Medicare = medicare,
                        GrossSalary = gross,
                        NetSalary = net,
                        Status = "Paid",
                        CreatedOn = payDate
                    };

                    await _payslipRepository.AddItemAsync(payslip);
                }

                result = await _payslipRepository.GetPayslipsWithCountAsync(request);
            }

            var items = result.result.Select(p => new PayslipItem
            {
                Id = p.Id,
                UserId = p.UserId,
                FullName = p.FullName,
                PayPeriodStart = p.PayPeriodStart,
                PayPeriodEnd = p.PayPeriodEnd,
                PayDate = p.PayDate,
                Currency = p.Currency,
                Country = p.Country,
                BaseSalary = p.BaseSalary,
                Hra = p.Hra,
                Allowances = p.Allowances,
                TaxDeductions = p.TaxDeductions,
                ProvidentFund = p.ProvidentFund,
                SocialSecurity = p.SocialSecurity,
                Medicare = p.Medicare,
                GrossSalary = p.GrossSalary,
                NetSalary = p.NetSalary,
                Status = p.Status
            }).ToList();

            var response = new BaseResponsePagination<GetPayslipsResponse>
            {
                Data = new GetPayslipsResponse { Payslips = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            if (request.PageCriteria != null && request.PageCriteria.EnablePage)
            {
                response.Meta = new Meta
                {
                    Skip = request.PageCriteria.Skip,
                    Take = request.PageCriteria.PageSize,
                    TotalCount = result.count
                };
            }
            else
            {
                response.Meta = new Meta
                {
                    TotalCount = result.count
                };
            }

            return response;
        }
    }

    // ---------- Create Payslip Handler ----------
    public class CreatePayslipHandler : IRequestHandler<CreatePayslipRequest, BaseResponse<CreatePayslipResponse>>
    {
        private readonly IPayslipRepository _payslipRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public CreatePayslipHandler(IPayslipRepository payslipRepository, IEmployeeRepository employeeRepository)
        {
            _payslipRepository = payslipRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<CreatePayslipResponse>> Handle(CreatePayslipRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var userId = dto.UserId ?? "DEMO_USER_ID";

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var emp = employees.result.FirstOrDefault(e => e.Id == userId);
            var fullName = emp?.FullName ?? "Alex New Joiner";

            double gross = dto.BaseSalary + dto.Hra + dto.Allowances;
            double deductions = dto.TaxDeductions + dto.ProvidentFund + dto.SocialSecurity + dto.Medicare;
            double net = gross - deductions;

            var payslip = new Payslip
            {
                UserId = userId,
                FullName = fullName,
                PayPeriodStart = dto.PayPeriodStart,
                PayPeriodEnd = dto.PayPeriodEnd,
                PayDate = dto.PayDate,
                Currency = dto.Currency ?? "USD",
                Country = dto.Country ?? "US",
                BaseSalary = dto.BaseSalary,
                Hra = dto.Hra,
                Allowances = dto.Allowances,
                TaxDeductions = dto.TaxDeductions,
                ProvidentFund = dto.ProvidentFund,
                SocialSecurity = dto.SocialSecurity,
                Medicare = dto.Medicare,
                GrossSalary = gross,
                NetSalary = net,
                Status = "Paid",
                CreatedOn = DateTime.UtcNow
            };

            payslip = await _payslipRepository.AddItemAsync(payslip);

            return new BaseResponse<CreatePayslipResponse>
            {
                Data = new CreatePayslipResponse
                {
                    PayslipId = payslip.Id,
                    NetSalary = payslip.NetSalary,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
