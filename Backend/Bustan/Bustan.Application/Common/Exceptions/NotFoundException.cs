
namespace Bustan.Application.Common.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        public string EntityName { get; }
        public object? Key { get; }

        public NotFoundException(string entityName, object? key = null)
            : base()
        {
            EntityName = entityName;
            Key = key;
        }
        //public NotFoundException(string message)
        //    : base(message)
        //{
        //}

        //public NotFoundException(string name, object key)
        //    : base($"{name} with id ({key}) was not found.")
        //{
        //}
    }

}
