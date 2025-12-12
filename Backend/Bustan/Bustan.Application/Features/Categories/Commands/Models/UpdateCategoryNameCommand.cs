using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.Categories.Commands.Models
{
    public class UpdateCategoryNameCommand
        :IRequest<Response<string>>
    {
        [JsonIgnore]
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; }
    }
}
