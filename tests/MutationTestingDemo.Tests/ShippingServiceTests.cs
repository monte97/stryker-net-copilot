using MutationTestingDemo.Models;
using MutationTestingDemo.Services;

namespace MutationTestingDemo.Tests;

public class ShippingServiceTests
{
    private readonly ShippingService _service = new();

    [Fact]
    public void CalculateShipping_ReturnsFreeShippingForVipRegardlessOfSubtotal()
    {
        var customer = new Customer { IsVip = true };

        Assert.Equal((0m, ShippingType.Free), _service.CalculateShipping(customer, 0m));
        Assert.Equal((0m, ShippingType.Free), _service.CalculateShipping(customer, 1000m));
    }

    [Fact]
    public void CalculateShipping_ReturnsFreeShippingForNonVipAbove500()
    {
        var customer = new Customer();

        Assert.Equal((0m, ShippingType.Free), _service.CalculateShipping(customer, 500.01m));
    }

    [Fact]
    public void CalculateShipping_ReturnsExpressShippingAbove100Through500()
    {
        var customer = new Customer();

        Assert.Equal((7.50m, ShippingType.Express), _service.CalculateShipping(customer, 100.01m));
        Assert.Equal((7.50m, ShippingType.Express), _service.CalculateShipping(customer, 500m));
    }

    [Fact]
    public void CalculateShipping_ReturnsStandardShippingAtOrBelow100()
    {
        var customer = new Customer();

        Assert.Equal((5m, ShippingType.Standard), _service.CalculateShipping(customer, 0m));
        Assert.Equal((5m, ShippingType.Standard), _service.CalculateShipping(customer, 100m));
    }
}
