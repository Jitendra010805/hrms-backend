using System.Collections.Generic;
using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    public class ChatMessageInput
    {
        public string? Role { get; set; } // "user" | "assistant"
        public string? Content { get; set; }
    }

    public class AskCopilotDto
    {
        public string? Prompt { get; set; }
        public List<ChatMessageInput> ChatHistory { get; set; } = new();
    }

    public class AskCopilotRequest : Request, IRequest<BaseResponse<AskCopilotResponse>>
    {
        public AskCopilotDto? RequestParam { get; set; }
    }
}
