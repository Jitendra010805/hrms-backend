namespace CoreFeature.Application.DTO
{
    public class DocumentItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? Category { get; set; }
        public string? FileUrl { get; set; }
        public DateTime UploadedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public string? RejectionReason { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }

    public class GetUserDocumentsResponse
    {
        public List<DocumentItem> Documents { get; set; } = new();
    }

    public class UploadDocumentResponse
    {
        public string? DocumentId { get; set; }
        public bool Success { get; set; }
    }

    public class VerifyDocumentResponse
    {
        public string? DocumentId { get; set; }
        public string? Status { get; set; }
        public bool Success { get; set; }
    }
}
