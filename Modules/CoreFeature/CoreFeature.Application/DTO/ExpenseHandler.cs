using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    // ---------- Get Expenses Handler ----------
    public class GetExpensesHandler : IRequestHandler<GetExpensesRequest, BaseResponsePagination<GetExpensesResponse>>
    {
        private readonly IExpenseClaimRepository _expenseRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetExpensesHandler(IExpenseClaimRepository expenseRepository, IEmployeeRepository employeeRepository)
        {
            _expenseRepository = expenseRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetExpensesResponse>> Handle(GetExpensesRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var param = request.RequestParam;
            var userId = param.UserId ?? "DEMO_USER_ID";
            
            var result = await _expenseRepository.GetExpenseClaimsWithCountAsync(request);

            // Auto-seed initial expense records if empty for the employee
            if (result.count == 0 && !string.IsNullOrEmpty(param.UserId))
            {
                var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                var emp = employees.result.FirstOrDefault(e => e.Id == userId);
                var fullName = emp?.FullName ?? "Alex New Joiner";

                var seedExpenses = new List<ExpenseClaim>
                {
                    new ExpenseClaim
                    {
                        UserId = userId,
                        FullName = fullName,
                        Title = "Client dinner - Kickoff meeting",
                        Amount = 120.50,
                        Category = "Meals",
                        ClaimDate = DateTime.UtcNow.AddDays(-10),
                        ReceiptUrl = "https://images.unsplash.com/photo-1414235077428-338989a2e8c0",
                        IsMileageClaim = false,
                        Status = "Approved",
                        ApprovedBy = "Michael Manager",
                        ApprovedAt = DateTime.UtcNow.AddDays(-9),
                        CreatedOn = DateTime.UtcNow.AddDays(-10)
                    },
                    new ExpenseClaim
                    {
                        UserId = userId,
                        FullName = fullName,
                        Title = "Travel to Seattle HQ",
                        Amount = 45.00,
                        Category = "Travel",
                        ClaimDate = DateTime.UtcNow.AddDays(-3),
                        ReceiptUrl = "",
                        IsMileageClaim = true,
                        MileageDistance = 75, // e.g. 75 miles * $0.60 standard rate
                        Status = "Pending",
                        CreatedOn = DateTime.UtcNow.AddDays(-3)
                    }
                };

                foreach (var exp in seedExpenses)
                {
                    await _expenseRepository.AddItemAsync(exp);
                }

                result = await _expenseRepository.GetExpenseClaimsWithCountAsync(request);
            }

            var items = result.result.Select(x => new ExpenseItem
            {
                Id = x.Id,
                UserId = x.UserId,
                FullName = x.FullName,
                Title = x.Title,
                Amount = x.Amount,
                Category = x.Category,
                ClaimDate = x.ClaimDate,
                ReceiptUrl = x.ReceiptUrl,
                IsMileageClaim = x.IsMileageClaim,
                MileageDistance = x.MileageDistance,
                Status = x.Status,
                RejectionReason = x.RejectionReason,
                ApprovedBy = x.ApprovedBy,
                ApprovedAt = x.ApprovedAt
            }).ToList();

            var response = new BaseResponsePagination<GetExpensesResponse>
            {
                Data = new GetExpensesResponse { Expenses = items },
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

    // ---------- Create Expense Claim Handler ----------
    public class CreateExpenseHandler : IRequestHandler<CreateExpenseRequest, BaseResponse<CreateExpenseResponse>>
    {
        private readonly IExpenseClaimRepository _expenseRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public CreateExpenseHandler(IExpenseClaimRepository expenseRepository, IEmployeeRepository employeeRepository)
        {
            _expenseRepository = expenseRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<CreateExpenseResponse>> Handle(CreateExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var userId = dto.UserId ?? "DEMO_USER_ID";

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var emp = employees.result.FirstOrDefault(e => e.Id == userId);
            var fullName = emp?.FullName ?? "Alex New Joiner";

            // If mileage claim, calculate amount automatically if not set (standard rate $0.60 per mile/km)
            double finalAmount = dto.Amount;
            if (dto.IsMileageClaim && dto.MileageDistance.HasValue)
            {
                finalAmount = Math.Round(dto.MileageDistance.Value * 0.60, 2);
            }

            var exp = new ExpenseClaim
            {
                UserId = userId,
                FullName = fullName,
                Title = dto.Title ?? "Expense Claim",
                Amount = finalAmount,
                Category = dto.Category ?? "Other",
                ClaimDate = DateTime.UtcNow,
                ReceiptUrl = dto.ReceiptUrl ?? "",
                IsMileageClaim = dto.IsMileageClaim,
                MileageDistance = dto.MileageDistance,
                Status = "Pending",
                CreatedOn = DateTime.UtcNow
            };

            exp = await _expenseRepository.AddItemAsync(exp);

            return new BaseResponse<CreateExpenseResponse>
            {
                Data = new CreateExpenseResponse
                {
                    ExpenseId = exp.Id,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Approve Expense Handler ----------
    public class ApproveExpenseHandler : IRequestHandler<ApproveExpenseRequest, BaseResponse<ApproveExpenseResponse>>
    {
        private readonly IExpenseClaimRepository _expenseRepository;

        public ApproveExpenseHandler(IExpenseClaimRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<BaseResponse<ApproveExpenseResponse>> Handle(ApproveExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.ExpenseId))
                throw new BadRequestException("Expense ID is required.");

            // Fetch the item
            var all = await _expenseRepository.GetExpenseClaimsWithCountAsync(new GetExpensesRequest
            {
                RequestParam = new GetExpensesDto()
            });
            var exp = all.result.FirstOrDefault(x => x.Id == dto.ExpenseId);

            if (exp == null)
                throw new NotFoundException($"ExpenseClaim with ID '{dto.ExpenseId}' not found.");

            exp.Status = dto.Status ?? "Approved";
            exp.RejectionReason = dto.RejectionReason;
            exp.ApprovedBy = dto.ApprovedBy ?? "Michael Manager";
            exp.ApprovedAt = DateTime.UtcNow;

            await _expenseRepository.UpdateItemAsync(exp.Id, exp);

            return new BaseResponse<ApproveExpenseResponse>
            {
                Data = new ApproveExpenseResponse
                {
                    ExpenseId = exp.Id,
                    Status = exp.Status,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
