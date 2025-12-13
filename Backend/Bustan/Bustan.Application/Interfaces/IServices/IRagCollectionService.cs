using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollecton.Commands.Models;
using Bustan.Application.Features.RagCollecton.Queries.Models;
using Bustan.Application.Features.RagCollecton.Queries.Results;
using WeaviateNET.Query.SearchOperator;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IRagCollectionService
    {
        Task<bool> IsExistAsync(string id);
        Task<PaginatedResult<RagCollectionDto>> GetRagCollectionPaginatedAsync(
            GetRagCollectionPaginatedQuery request);
        Task<RagCollectionDetailsDto> GetRagCollectionDetailsAsync(
            string colId);
        Task<string> AddRagCollectionAsync(
            AddRagCollectionCommand command);

        Task UpdatePrimeRagCollectionAsync(
            string colId);
        Task DeleteRagCollectionAsync(string colId);
        Task<string> GetPrimaryCollectionNameAsync();
    }
}
