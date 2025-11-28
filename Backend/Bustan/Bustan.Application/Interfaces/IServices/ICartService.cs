namespace Bustan.Application.Interfaces.IServices
{
    public interface ICartService
    {
        Task<bool> IsExistAsync(string id);
    }
}
