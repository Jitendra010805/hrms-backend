namespace CoreFeature.Application.DTO
{
    // ---------- Postings ----------
    public class JobPostingItem
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime PostedDate { get; set; }
    }

    public class GetJobPostingsResponse
    {
        public List<JobPostingItem> Jobs { get; set; } = new();
    }

    public class CreateJobPostingResponse
    {
        public string? JobPostingId { get; set; }
        public bool Success { get; set; }
    }

    // ---------- Candidates ----------
    public class JobCandidateItem
    {
        public string? Id { get; set; }
        public string? JobPostingId { get; set; }
        public string? CandidateName { get; set; }
        public string? Email { get; set; }
        public string? ResumeUrl { get; set; }
        public string? Stage { get; set; }
        public string? Feedback { get; set; }
    }

    public class GetJobCandidatesResponse
    {
        public List<JobCandidateItem> Candidates { get; set; } = new();
    }

    public class CreateJobCandidateResponse
    {
        public string? CandidateId { get; set; }
        public bool Success { get; set; }
    }

    public class UpdateJobCandidateStageResponse
    {
        public string? CandidateId { get; set; }
        public string? Stage { get; set; }
        public bool Success { get; set; }
    }
}
