using MutationTestingDemo.Exceptions;
using MutationTestingDemo.Interfaces;
using MutationTestingDemo.Models;
using MutationTestingDemo.Services;

namespace MutationTestingDemo.Tests;

public class OrderServiceTests
{
    [Fact]
    public void ProcessOrder_ThrowsInvalidOrderException_WhenItemsAreEmpty()
    {
        var service = new OrderService(new StubDiscountService(), new StubShippingService());
        var order = new Order { Items = [] };

        Assert.Throws<InvalidOrderException>(() => service.ProcessOrder(order));
    }

    [Fact]
    public void ProcessOrder_ThrowsInvalidOrderException_WhenItemsAreMissing()
    {
        var service = new OrderService(new StubDiscountService(), new StubShippingService());
        var order = new Order { Items = null! };

        Assert.Throws<InvalidOrderException>(() => service.ProcessOrder(order));
    }

    [Fact]
    public void ProcessOrder_CalculatesSubtotalUsesServicesAndReturnsAllOrderTotals()
    {
        var customer = new Customer { Name = "Ada" };
        var discountService = new StubDiscountService { DiscountToReturn = 12.50m };
        var shippingService = new StubShippingService
        {
            ShippingToReturn = (7.50m, ShippingType.Express)
        };
        var service = new OrderService(discountService, shippingService);
        var order = new Order
        {
            Customer = customer,
            Items =
            [
                new OrderItem { ProductName = "First", UnitPrice = 10m, Quantity = 2 },
                new OrderItem { ProductName = "Second", UnitPrice = 25m, Quantity = 3 }
            ]
        };

        var result = service.ProcessOrder(order);

        Assert.Equal(95m, result.Subtotal);
        Assert.Equal(12.50m, result.DiscountAmount);
        Assert.Equal(7.50m, result.ShippingCost);
        Assert.Equal(ShippingType.Express, result.ShippingType);
        Assert.Equal(90m, result.Total);
        Assert.Equal(OrderStatus.Confirmed, result.Status);
        Assert.Same(customer, discountService.CustomerReceived);
        Assert.Equal(95m, discountService.SubtotalReceived);
        Assert.Same(customer, shippingService.CustomerReceived);
        Assert.Equal(95m, shippingService.SubtotalReceived);
    }

    [Fact]
    public void ProcessOrder_RequiresReview_WhenTotalIsZero()
    {
        var service = new OrderService(
            new StubDiscountService { DiscountToReturn = 10m },
            new StubShippingService { ShippingToReturn = (0m, ShippingType.Free) });
        var order = new Order
        {
            Items = [new OrderItem { UnitPrice = 10m, Quantity = 1 }]
        };

        var result = service.ProcessOrder(order);

        Assert.Equal(0m, result.Total);
        Assert.Equal(OrderStatus.RequiresReview, result.Status);
    }

    [Fact]
    public void ProcessOrder_RequiresReview_WhenTotalIsNegative()
    {
        var service = new OrderService(
            new StubDiscountService { DiscountToReturn = 11m },
            new StubShippingService { ShippingToReturn = (0m, ShippingType.Free) });
        var order = new Order
        {
            Items = [new OrderItem { UnitPrice = 10m, Quantity = 1 }]
        };

        var result = service.ProcessOrder(order);

        Assert.Equal(-1m, result.Total);
        Assert.Equal(OrderStatus.RequiresReview, result.Status);
    }

    private sealed class StubDiscountService : IDiscountService
    {
        public decimal DiscountToReturn { get; init; }
        public Customer? CustomerReceived { get; private set; }
        public decimal SubtotalReceived { get; private set; }

        public decimal CalculateDiscount(Customer customer, decimal subtotal)
        {
            CustomerReceived = customer;
            SubtotalReceived = subtotal;
            return DiscountToReturn;
        }
    }

    private sealed class StubShippingService : IShippingService
    {
        public (decimal Cost, ShippingType Type) ShippingToReturn { get; init; }
        public Customer? CustomerReceived { get; private set; }
        public decimal SubtotalReceived { get; private set; }

        public (decimal Cost, ShippingType Type) CalculateShipping(Customer customer, decimal subtotal)
        {
            CustomerReceived = customer;
            SubtotalReceived = subtotal;
            return ShippingToReturn;
        }
    }
}
