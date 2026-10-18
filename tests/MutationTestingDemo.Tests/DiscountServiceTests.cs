using MutationTestingDemo.Models;
using MutationTestingDemo.Services;

namespace MutationTestingDemo.Tests;

public class DiscountServiceTests
{
    private readonly DiscountService _service = new();

    [Theory]
    [InlineData(false, 0, 100, 0)]
    [InlineData(true, 0, 100, 15)]
    [InlineData(false, 0, 200, 0)]
    [InlineData(false, 0, 200.01, 10.0005)]
    [InlineData(false, 2, 100, 0)]
    [InlineData(false, 3, 100, 10)]
    [InlineData(true, 3, 100, 25)]
    [InlineData(true, 3, 300, 75)]
    public void CalculateDiscount_AppliesEligibleDiscountsAndCapsAt25Percent(
        bool isVip,
        int loyaltyYears,
        decimal subtotal,
        decimal expectedDiscount)
    {
        var customer = new Customer { IsVip = isVip, LoyaltyYears = loyaltyYears };

        var discount = _service.CalculateDiscount(customer, subtotal);

        Assert.Equal(expectedDiscount, discount);
    }
}
