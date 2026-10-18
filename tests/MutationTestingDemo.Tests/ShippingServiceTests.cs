using MutationTestingDemo.Models;
using MutationTestingDemo.Services;

namespace MutationTestingDemo.Tests;

public class ShippingServiceTests
{
    private readonly ShippingService _service = new();

    [Theory]
    [InlineData(true, 0, 0, ShippingType.Free)]
    [InlineData(false, 500.01, 0, ShippingType.Free)]
    [InlineData(false, 500, 7.50, ShippingType.Express)]
    [InlineData(false, 100.01, 7.50, ShippingType.Express)]
    [InlineData(false, 100, 5, ShippingType.Standard)]
    [InlineData(false, 0, 5, ShippingType.Standard)]
    public void CalculateShipping_SelectsCostAndTypeForCustomerAndSubtotal(
        bool isVip,
        decimal subtotal,
        decimal expectedCost,
        ShippingType expectedType)
    {
        var customer = new Customer { IsVip = isVip };

        var (cost, type) = _service.CalculateShipping(customer, subtotal);

        Assert.Equal(expectedCost, cost);
        Assert.Equal(expectedType, type);
    }
}
