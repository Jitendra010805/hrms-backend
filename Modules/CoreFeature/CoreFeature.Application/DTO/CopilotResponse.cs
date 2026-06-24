using System.Collections.Generic;

namespace CoreFeature.Application.DTO
{
    public class AskCopilotResponse
    {
        public string? Answer { get; set; }
        public List<string> SuggestedPrompts { get; set; } = new();
    }
}
