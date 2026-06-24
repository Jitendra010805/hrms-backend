using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- DO-01: Get User Documents ----------
    public class GetUserDocumentsDto
    {
        public string? UserId { get; set; }
        public string? Status { get; set; } // "Pending", "Approved", "Rejected"
        public string? Category { get; set; } // "ID", "WorkAuth", "Tax", "Other"
    }

    public class GetUserDocumentsRequest : Request, IRequest<BaseResponsePagination<GetUserDocumentsResponse>>
    {
        public GetUserDocumentsDto? RequestParam { get; set; }
    }

    // ---------- DO-02: Upload Document ----------
    public class UploadDocumentDto
    {
        public string? UserId { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? Category { get; set; } // "ID", "WorkAuth", "Tax", "Other"
        public string? FileUrl { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class UploadDocumentRequest : ExecutionRequest, IRequest<BaseResponse<UploadDocumentResponse>>
    {
        public UploadDocumentDto? RequestParam { get; set; }
    }

    // ---------- DO-03: Verify Document (HR only) ----------
    public class VerifyDocumentDto
    {
        public string? DocumentId { get; set; }
        public string? Status { get; set; } // "Approved", "Rejected"
        public string? RejectionReason { get; set; }
        public string? VerifiedBy { get; set; }
    }

    public class VerifyDocumentRequest : ExecutionRequest, IRequest<BaseResponse<VerifyDocumentResponse>>
    {
        public VerifyDocumentDto? RequestParam { get; set; }
    }
}
