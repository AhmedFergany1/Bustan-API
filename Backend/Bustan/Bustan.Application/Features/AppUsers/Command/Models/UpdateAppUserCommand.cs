using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.AppUsers.Command.Models
{
    public record UpdateAppUserCommand: IRequest<Response<string>>
    {
        [JsonIgnore]
        public string Id { get; set; } = string.Empty;
        public string FName { get; set; }
        public string LName { get; set; }
        public string UserName { get; set; }
        public string City { get; set; }
        //public string PhoneNumber { get; set; }
    }
}
