namespace Bustan.Application.AI.IServices
{
    public interface IAIService
    {
        Task<string> ConvertToSql(string question);
        Task<string> ExplainResult(string question, object data);
    }
}
