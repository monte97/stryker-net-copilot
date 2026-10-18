using MutationTestingDemo.Interfaces;
using MutationTestingDemo.Models;

namespace MutationTestingDemo.Services;

public class ShippingService : IShippingService
{
    public (decimal Cost, ShippingType Type) CalculateShipping(Customer customer, decimal subtotal)
    {
        throw new NotImplementedException();
    }
}
