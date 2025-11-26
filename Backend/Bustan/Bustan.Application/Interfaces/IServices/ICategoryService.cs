
namespace Bustan.Application.Interfaces.IServices
{
    public interface ICategoryService
    {
        Task<bool> IsNameExistAsync(string name, string? id = null);
        Task<bool> IsExistAsync(string id);
    }
}
