using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.AppUsers.Command.Models
{
    public record BlockAndUnBlockAppUserByIdCommand : IRequest<Response<string>>
    {
        public string Id { get; set; }

        [JsonIgnore]
        public bool Block { get; set; }

        public BlockAndUnBlockAppUserByIdCommand(string id, bool block = true)
        {
            Id = id;
            Block = block;
        }
    }
}
