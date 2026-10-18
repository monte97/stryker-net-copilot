using MutationTestingDemo.Exceptions;
using MutationTestingDemo.Interfaces;
using MutationTestingDemo.Models;
using MutationTestingDemo.Services;

namespace MutationTestingDemo.Tests;

public class OrderServiceTests
{
    [Fact]
    public void ProcessOrder_ThrowsWhenItemsAreEmpty()
    {
        var discountService = new StubDiscountService(0m);
        var shippingService = new StubShippingService(0m, ShippingType.Standard);
        var service = new OrderService(discountService, shippingService);

        var exception = Assert.Throws<InvalidOrderException>(() =>
            service.ProcessOrder(new Order { Items = [] }));

        Assert.Equal("L'ordine deve contenere almeno un prodotto.", exception.Message);
        Assert.Equal(0, discountService.CallCount);
        Assert.Equal(0, shippingService.CallCount);
    }

    [Fact]
    public void ProcessOrder_ThrowsWhenItemsAreNull()
    {
        var discountService = new StubDiscountService(0m);
        var shippingService = new StubShippingService(0m, ShippingType.Standard);
        var service = new OrderService(discountService, shippingService);

        var exception = Assert.Throws<InvalidOrderException>(() =>
            service.ProcessOrder(new Order { Items = null! }));

        Assert.Equal("L'ordine deve contenere almeno un prodotto.", exception.Message);
        Assert.Equal(0, discountService.CallCount);
        Assert.Equal(0, shippingService.CallCount);
    }

    [Fact]
    public void ProcessOrder_CalculatesSubtotalPassesItToServicesAndConfirmsPositiveTotal()
    {
        var customer = new Customer { Name = "Ada", IsVip = true };
        var discountService = new StubDiscountService(12m);
        var shippingService = new StubShippingService(7.50m, ShippingType.Express);
        var service = new OrderService(discountService, shippingService);
        var order = new Order
        {
            Customer = customer,
            Items =
            [
                new OrderItem { ProductName = "Book", UnitPrice = 10m, Quantity = 2 },
                new OrderItem { ProductName = "Pen", UnitPrice = 3.50m, Quantity = 4 }
            ]
        };

        var result = service.ProcessOrder(order);

        Assert.Equal(34m, result.Subtotal);
        Assert.Equal(12m, result.DiscountAmount);
        Assert.Equal(7.50m, result.ShippingCost);
        Assert.Equal(ShippingType.Express, result.ShippingType);
        Assert.Equal(29.50m, result.Total);
        Assert.Equal(OrderStatus.Confirmed, result.Status);
        Assert.Equal(1, discountService.CallCount);
        Assert.Same(customer, discountService.Customer);
        Assert.Equal(34m, discountService.Subtotal);
        Assert.Equal(1, shippingService.CallCount);
        Assert.Same(customer, shippingService.Customer);
        Assert.Equal(34m, shippingService.Subtotal);
    }

    [Fact]
    public void ProcessOrder_RequiresReviewWhenTotalIsZero()
    {
        var service = new OrderService(
            new StubDiscountService(15m),
            new StubShippingService(5m, ShippingType.Standard));
        var order = new Order
        {
            Items = [new OrderItem { UnitPrice = 10m, Quantity = 1 }]
        };

        var result = service.ProcessOrder(order);

        Assert.Equal(0m, result.Total);
        Assert.Equal(OrderStatus.RequiresReview, result.Status);
    }

    private sealed class StubDiscountService(decimal discount) : IDiscountService
    {
        public int CallCount { get; private set; }
        public Customer? Customer { get; private set; }
        public decimal Subtotal { get; private set; }

        public decimal CalculateDiscount(Customer customer, decimal subtotal)
        {
            CallCount++;
            Customer = customer;
            Subtotal = subtotal;
            return discount;
        }
    }

    private sealed class StubShippingService(decimal cost, ShippingType type) : IShippingService
    {
        public int CallCount { get; private set; }
        public Customer? Customer { get; private set; }
        public decimal Subtotal { get; private set; }

        public (decimal Cost, ShippingType Type) CalculateShipping(Customer customer, decimal subtotal)
        {
            CallCount++;
            Customer = customer;
            Subtotal = subtotal;
            return (cost, type);
        }
    }
}
