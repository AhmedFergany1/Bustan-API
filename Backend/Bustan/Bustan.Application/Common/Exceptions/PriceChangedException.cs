

namespace Bustan.Application.Common.Exceptions
{
    public class PriceChangedException : Exception
    {
        public string ProductName { get; }
        public decimal OldPrice { get; }
        public decimal NewPrice { get; }

        public PriceChangedException(string productName, decimal oldPrice, decimal newPrice)
        {
            ProductName = productName;
            OldPrice = oldPrice;
            NewPrice = newPrice;
        }
    }
}
