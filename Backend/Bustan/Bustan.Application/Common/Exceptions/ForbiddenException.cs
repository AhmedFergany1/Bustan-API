
namespace Bustan.Application.Common.Exceptions
{
    public class ForbiddenException : ApplicationException
    {
        public ForbiddenException(string message)
            : base(message)
        {
        }

        public ForbiddenException(string name, string name2)
            : base($"{name} does not belong to this {name2}")
        {
        }
    }

}
