using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollectionFiles.Commands.Models;
using Bustan.Application.Features.RagCollectionFiles.Queries.Models;
using Bustan.Application.Features.RagCollectionFiles.Queries.Results;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IRagCollectionFileService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> UploadRagCollectionFileAsync(
            UploadRagCollectionFileCommand cmd);
        Task<bool> IsNameExistInCollectionAsync(
           string name, string colId);
        Task<PaginatedResult<RagCollectionFileDto>> GetRagCollectionFilesPaginatedAsync(
            GetRagCollectionFilesPaginatedQuery request);

        Task<RagCollectionFileDetailsDto> GetRagCollectionFileDetailsAsync(
            string fileId);

        Task<string> GetFilePathAsync(string fileId);
    }
}
