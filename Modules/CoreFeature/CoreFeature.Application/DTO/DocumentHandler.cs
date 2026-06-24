using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    // ---------- Get User Documents Handler ----------
    public class GetUserDocumentsHandler : IRequestHandler<GetUserDocumentsRequest, BaseResponsePagination<GetUserDocumentsResponse>>
    {
        private readonly IUserDocumentRepository _documentRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetUserDocumentsHandler(IUserDocumentRepository documentRepository, IEmployeeRepository employeeRepository)
        {
            _documentRepository = documentRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetUserDocumentsResponse>> Handle(GetUserDocumentsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var param = request.RequestParam;
            var userId = param.UserId ?? "DEMO_USER_ID";
            
            var result = await _documentRepository.GetUserDocumentsWithCountAsync(request);

            // Auto-seed default compliance files if empty for this user
            if (result.count == 0 && !string.IsNullOrEmpty(param.UserId))
            {
                var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                var emp = employees.result.FirstOrDefault(e => e.Id == userId);
                var fullName = emp?.FullName ?? "Alex New Joiner";

                var initialDocs = new List<UserDocument>
                {
                    new UserDocument
                    {
                        UserId = userId,
                        FullName = fullName,
                        FileName = "Passport_Scan.pdf",
                        FileType = "application/pdf",
                        Category = "ID",
                        FileUrl = "https://example.com/passport_scan.pdf",
                        UploadedAt = DateTime.UtcNow.AddDays(-15),
                        ExpiryDate = DateTime.UtcNow.AddYears(8),
                        Status = "Approved",
                        VerifiedBy = "HR Specialist",
                        VerifiedAt = DateTime.UtcNow.AddDays(-14),
                        CreatedOn = DateTime.UtcNow.AddDays(-15)
                    },
                    new UserDocument
                    {
                        UserId = userId,
                        FullName = fullName,
                        FileName = "Form_W4_Tax_Declaration.pdf",
                        FileType = "application/pdf",
                        Category = "Tax",
                        FileUrl = "https://example.com/form_w4.pdf",
                        UploadedAt = DateTime.UtcNow.AddDays(-2),
                        ExpiryDate = DateTime.UtcNow.AddYears(1),
                        Status = "Pending",
                        CreatedOn = DateTime.UtcNow.AddDays(-2)
                    }
                };

                foreach (var doc in initialDocs)
                {
                    await _documentRepository.AddItemAsync(doc);
                }

                result = await _documentRepository.GetUserDocumentsWithCountAsync(request);
            }

            var items = result.result.Select(d => new DocumentItem
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = d.FullName,
                FileName = d.FileName,
                FileType = d.FileType,
                Category = d.Category,
                FileUrl = d.FileUrl,
                UploadedAt = d.UploadedAt,
                ExpiryDate = d.ExpiryDate,
                Status = d.Status,
                RejectionReason = d.RejectionReason,
                VerifiedBy = d.VerifiedBy,
                VerifiedAt = d.VerifiedAt
            }).ToList();

            var response = new BaseResponsePagination<GetUserDocumentsResponse>
            {
                Data = new GetUserDocumentsResponse { Documents = items },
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

    // ---------- Upload Document Handler ----------
    public class UploadDocumentHandler : IRequestHandler<UploadDocumentRequest, BaseResponse<UploadDocumentResponse>>
    {
        private readonly IUserDocumentRepository _documentRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public UploadDocumentHandler(IUserDocumentRepository documentRepository, IEmployeeRepository employeeRepository)
        {
            _documentRepository = documentRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<UploadDocumentResponse>> Handle(UploadDocumentRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var userId = dto.UserId ?? "DEMO_USER_ID";

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var emp = employees.result.FirstOrDefault(e => e.Id == userId);
            var fullName = emp?.FullName ?? "Alex New Joiner";

            var doc = new UserDocument
            {
                UserId = userId,
                FullName = fullName,
                FileName = dto.FileName ?? "document.pdf",
                FileType = dto.FileType ?? "application/pdf",
                Category = dto.Category ?? "Other",
                FileUrl = dto.FileUrl ?? "https://example.com/mock_file.pdf",
                UploadedAt = DateTime.UtcNow,
                ExpiryDate = dto.ExpiryDate,
                Status = "Pending",
                CreatedOn = DateTime.UtcNow
            };

            doc = await _documentRepository.AddItemAsync(doc);

            return new BaseResponse<UploadDocumentResponse>
            {
                Data = new UploadDocumentResponse
                {
                    DocumentId = doc.Id,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Verify Document Handler ----------
    public class VerifyDocumentHandler : IRequestHandler<VerifyDocumentRequest, BaseResponse<VerifyDocumentResponse>>
    {
        private readonly IUserDocumentRepository _documentRepository;

        public VerifyDocumentHandler(IUserDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<BaseResponse<VerifyDocumentResponse>> Handle(VerifyDocumentRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.DocumentId))
                throw new BadRequestException("Document ID is required.");

            // Get the document
            var allDocs = await _documentRepository.GetUserDocumentsWithCountAsync(new GetUserDocumentsRequest
            {
                RequestParam = new GetUserDocumentsDto() // empty fetch
            });
            var doc = allDocs.result.FirstOrDefault(d => d.Id == dto.DocumentId);

            if (doc == null)
                throw new NotFoundException($"UserDocument with ID '{dto.DocumentId}' not found.");

            doc.Status = dto.Status ?? "Approved";
            doc.RejectionReason = dto.RejectionReason;
            doc.VerifiedBy = dto.VerifiedBy ?? "HR Administrator";
            doc.VerifiedAt = DateTime.UtcNow;

            await _documentRepository.UpdateItemAsync(doc.Id, doc);

            return new BaseResponse<VerifyDocumentResponse>
            {
                Data = new VerifyDocumentResponse
                {
                    DocumentId = doc.Id,
                    Status = doc.Status,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
