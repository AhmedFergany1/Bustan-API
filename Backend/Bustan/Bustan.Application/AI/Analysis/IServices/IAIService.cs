using Bustan.Application.AI.RAG.DTOs;

namespace Bustan.Application.AI.Analysis.IServices
{
    public interface IAIService
    {
        Task<string> ConvertToSql(string question);
        Task<string> ExplainResult(string question, object data);

        Task<IntentDto> ExtractIntentAsync(List<ChatMessageDto> history);
        Task<string> GenerateRecommendationAsync(IntentDto intent,
            List<ProductRagDto> candidates,List<ChatMessageDto> history);
    }
}
