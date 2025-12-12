namespace Bustan.Application.AI.Analysis.IServices
{
    public interface ISqlExecutor
    {
        Task<List<Dictionary<string, object>>> Execute(string sql);
    }
}
