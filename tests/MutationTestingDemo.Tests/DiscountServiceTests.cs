using MutationTestingDemo.Models;
using MutationTestingDemo.Services;

namespace MutationTestingDemo.Tests;

public class DiscountServiceTests
{
    private readonly DiscountService _service = new();

    [Fact]
    public void CalculateDiscount_ReturnsZero_WhenNoDiscountConditionsApply()
    {
        var customer = new Customer { LoyaltyYears = 2 };

        Assert.Equal(0m, _service.CalculateDiscount(customer, 200m));
    }

    [Fact]
    public void CalculateDiscount_AppliesVipDiscount()
    {
        var customer = new Customer { IsVip = true };

        Assert.Equal(15m, _service.CalculateDiscount(customer, 100m));
    }

    [Fact]
    public void CalculateDiscount_AppliesHighSubtotalDiscountOnlyAbove200()
    {
        var customer = new Customer();

        Assert.Equal(0m, _service.CalculateDiscount(customer, 200m));
        Assert.Equal(10.05m, _service.CalculateDiscount(customer, 201m));
    }

    [Fact]
    public void CalculateDiscount_AppliesLoyaltyDiscountStartingAtThreeYears()
    {
        var customer = new Customer { LoyaltyYears = 2 };
        Assert.Equal(0m, _service.CalculateDiscount(customer, 100m));

        customer.LoyaltyYears = 3;
        Assert.Equal(10m, _service.CalculateDiscount(customer, 100m));
    }

    [Fact]
    public void CalculateDiscount_AddsEligiblePercentages()
    {
        var vipAndLoyalCustomer = new Customer { IsVip = true, LoyaltyYears = 3 };
        var vipCustomer = new Customer { IsVip = true };

        Assert.Equal(25m, _service.CalculateDiscount(vipAndLoyalCustomer, 100m));
        Assert.Equal(40.20m, _service.CalculateDiscount(vipCustomer, 201m));
        Assert.Equal(50.25m, _service.CalculateDiscount(vipAndLoyalCustomer, 201m));
    }

    [Fact]
    public void CalculateDiscount_CapsCombinedPercentageAt25Percent()
    {
        var customer = new Customer { IsVip = true, LoyaltyYears = 3 };

        Assert.Equal(50m, _service.CalculateDiscount(customer, 200m));
        Assert.Equal(250m, _service.CalculateDiscount(customer, 1000m));
    }
}
