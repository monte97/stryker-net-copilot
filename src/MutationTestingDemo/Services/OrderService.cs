using MutationTestingDemo.Exceptions;
using MutationTestingDemo.Interfaces;
using MutationTestingDemo.Models;

namespace MutationTestingDemo.Services;

public class OrderService
{
    private readonly IDiscountService _discountService;
    private readonly IShippingService _shippingService;

    public OrderService(IDiscountService discountService, IShippingService shippingService)
    {
        _discountService = discountService;
        _shippingService = shippingService;
    }

    public OrderResult ProcessOrder(Order order)
    {
        throw new NotImplementedException();
    }
}
