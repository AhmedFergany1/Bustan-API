using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollectionFiles.Commands.Models;
using Bustan.Application.Features.RagCollectionFiles.Enums;
using Bustan.Application.Features.RagCollectionFiles.Queries.Models;
using Bustan.Application.Features.RagCollectionFiles.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class RagCollectionFileService : IRagCollectionFileService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileService _fileService;

        public RagCollectionFileService(
            IUnitOfWorkRepository unit,
            IMapper mapper,
            ICurrentUserService currentUserService,
            IFileService fileService)
        {
            _unit = unit;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _fileService = fileService;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.RagCollectionFilesRepository
                .IsExistByIdAsync(id);
        }
        public async Task<bool> IsNameExistInCollectionAsync(
            string name, string colId)
        {
            var exist = await _unit.RagCollectionFilesRepository
                .FindAsync(f => f.Name == name && f.RagCollectionId == colId);

            return exist != null;
        }

        public async Task<string> UploadRagCollectionFileAsync(
            UploadRagCollectionFileCommand cmd)
        {
            var collection = await _unit.RagCollectionRepository
                .FindAsync(c => c.Id == cmd.RagCollectionId) ??
                throw new NotFoundException("RagCollection", cmd.RagCollectionId);

            var fileUrl = await _fileService
                .UploadFileAsync(cmd.File, "ragfiles");

            var ragCollectionFile = new RagCollectionFile()
            {
                Name = cmd.Name,
                RagCollectionId = cmd.RagCollectionId,
                FileUrl = fileUrl,
                UploadedAt = DateTime.UtcNow
            };

            var newRagFile = await _unit.RagCollectionFilesRepository
                .AddAsync(ragCollectionFile);

            await _unit.CompleteAsync();

            return collection.Name;
        }


        public async Task<PaginatedResult<RagCollectionFileDto>> GetRagCollectionFilesPaginatedAsync(
            GetRagCollectionFilesPaginatedQuery request)
        {
            IQueryable<RagCollectionFile> query = _unit.RagCollectionFilesRepository
                .FindAllAsQuarable(includes: ["Collection"]);

            if(request.CollectionId != null)
                query = query.Where(f => 
                    f.RagCollectionId == request.CollectionId);

            if (request.FromDate.HasValue)
                query = query.Where(r => r.UploadedAt >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(r => r.UploadedAt <= request.ToDate);

            query = (request.SortField, request.SortDirection) switch
            {
                (RagCollectionFileSortField.Name, SortDirection.Asc)
                    => query.OrderBy(r => r.Name),

                (RagCollectionFileSortField.Name, SortDirection.Desc)
                    => query.OrderByDescending(r => r.Name),

                (RagCollectionFileSortField.CreatedAt, SortDirection.Asc)
                    => query.OrderBy(r => r.UploadedAt),

                (RagCollectionFileSortField.CreatedAt, SortDirection.Desc)
                    => query.OrderByDescending(r => r.UploadedAt),


                (_, SortDirection.Asc)
                    => query.OrderBy(r => r.UploadedAt),

                _ => query.OrderByDescending(r => r.UploadedAt)
            };

            return await query
                .ProjectTo<RagCollectionFileDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(
                    request.PageNumber,
                    request.PageSize
                );
        }

        public async Task<RagCollectionFileDetailsDto> GetRagCollectionFileDetailsAsync(
            string fileId)
        {
            var fileDetails = await _unit.RagCollectionFilesRepository
                .FindAsync(f => f.Id == fileId, ["Collection"]) ??
                throw new NotFoundException("RagCollectionFile", fileId);

            var fileDetailsDto = _mapper
                .Map<RagCollectionFileDetailsDto>(fileDetails);

            return fileDetailsDto;
        }

        public async Task<string> GetFilePathAsync(string fileId)
        {
            var file = await _unit.RagCollectionFilesRepository
                .FindAsync(f => f.Id == fileId) ??
                throw new NotFoundException("RagCollectionFile", fileId);

            return file.FileUrl;
        }
    }
}
