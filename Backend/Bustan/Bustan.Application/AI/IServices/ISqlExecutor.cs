

namespace Bustan.Application.AI.IServices
{
    public interface ISqlExecutor
    {
        Task<List<Dictionary<string, object>>> Execute(string sql);
    }
}
