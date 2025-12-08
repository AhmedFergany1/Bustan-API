using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.Features.AppUsers.Command.Models
{
    public record UpdateAppUserCommand: IRequest<Response<string>>
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string UserName { get; set; }
        public string City { get; set; }
        //public string PhoneNumber { get; set; }
    }
}
