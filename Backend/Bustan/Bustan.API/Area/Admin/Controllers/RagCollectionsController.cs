using Bustan.API.Controllers.Base;
using Bustan.Application.Features.RagCollectionFiles.Commands.Models;
using Bustan.Application.Features.RagCollectionFiles.Queries.Models;
using Bustan.Application.Features.RagCollecton.Commands.Models;
using Bustan.Application.Features.RagCollecton.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/rag/collections")]
    [Authorize(Roles = "Admin")]
    public class RagCollectionsController : AppControllerBase
    {
        private readonly IWebHostEnvironment _env;
        public RagCollectionsController(IWebHostEnvironment env)
        {
            _env = env;
        }
        [HttpGet("paginated")]
        public async Task<IActionResult> GetRagCollectionsPaginated(
           [FromQuery] GetRagCollectionPaginatedQuery query)
        {
            var response = await Mediator.Send(query);

            return Ok(response);
        }

        [HttpGet("{ragId}")]
        public async Task<IActionResult> GetRagCollectionById(
            [FromRoute] string ragId)
        {
            var response = await Mediator.Send(
                new GetRagCollectionDetailsQuery(ragId));

            return NewResult(response);
        }

        [HttpPost]
        public async Task<IActionResult> PostRagCollection(
            [FromBody] AddRagCollectionCommand command)
        {
            var response = await Mediator.Send(command);

            return NewResult(response);
        }

        [HttpPut("{ragId}")]
        public async Task<IActionResult> PrimeRagCollection(
            [FromRoute] string ragId)
        {
            var response = await Mediator.Send(
                new UpdatePrimeRagCollectionCommand(ragId));

            return NewResult(response);
        }

        [HttpDelete("{ragId}")]
        public async Task<IActionResult> SoftDeleteRagCollection(
            [FromRoute] string ragId)
        {
            var response = await Mediator.Send(
                new DeleteRagCollectionCommand(ragId));

            return NewResult(response);
        }

        [HttpPost("{colId}/files")]
        public async Task<IActionResult> UploadAndIndex([FromRoute] string colId,
           [FromForm] UploadRagCollectionFileCommand cmd)
        {
            cmd.RagCollectionId = colId;
            var response = await Mediator.Send(cmd);

            return NewResult(response);
        }

        [HttpGet("files/paginated")]
        public async Task<IActionResult> GetCollectionFilePaginated(
            [FromQuery] GetRagCollectionFilesPaginatedQuery query)
        {
            var response = await Mediator.Send(query);

            return Ok(response);
        }

        [HttpGet("files/{fileId}")]
        public async Task<IActionResult> GetCollectionFileDetails(
            [FromRoute] string fileId)
        {
            var response = await Mediator.Send(
                new GetRagCollectionFileDetailsQuery(fileId));

            return Ok(response);
        }

        [HttpGet("files/{id}/open")]
        public async Task<IActionResult> OpenFile(string id)
        {
            var fileUrl = await Mediator.Send(
                new OpenRagCollectionFileQuery(id));

            if (fileUrl == null)
                return NotFound();

            var path = Path.Combine(
                _env.WebRootPath,
                fileUrl.TrimStart('/')
                    .Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (!System.IO.File.Exists(path))
                return NotFound();

            var contentType = GetContentType(path);

            return PhysicalFile(
                path,
                contentType,
                enableRangeProcessing: true
            );
        }

        private static string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();
            return provider.TryGetContentType(path, out var type)
                ? type
                : "application/octet-stream";
        }
    }
}
