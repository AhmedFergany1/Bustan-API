

using Bustan.Application.Features.RagCollectionFiles.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.RagCollectionFiles
{
    public partial class RagCollectionFileProfile
    {
        private void GetRagCollectionFilesPaginatedMapping()
        {
            CreateMap<RagCollectionFile, RagCollectionFileDto>();
        }
    }
}
