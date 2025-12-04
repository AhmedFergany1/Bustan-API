using Bustan.Application.Common.Bases;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Orders.Commands.Models
{
    public record UploadInvoicePdfCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string OrderId { get; set; }
        public IFormFile PdfFile { get; set; }
    }
}
