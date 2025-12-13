using Bustan.Application.Features.RagCollectionFiles.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.RagCollectionFiles
{
    public partial class RagCollectionFileProfile
    {
        private void GetRagCollectionFileDetailsMapping()
        {
            CreateMap<RagCollectionFile, RagCollectionFileDetailsDto>()
                .ForMember(des => des.RagCollectionName, opt =>
                    opt.MapFrom(src => src.Collection.Name));
        }
    }
}

