
namespace Bustan.Application.Common.Exceptions
{
    public class InsufficientStockException : Exception
    {
        public string ProductName { get; }
        public int Available { get; }
        public int Requested { get; }

        public InsufficientStockException(
            string productName, int available, int requested)
        {
            ProductName = productName;
            Available = available;
            Requested = requested;
        }
    }
}
