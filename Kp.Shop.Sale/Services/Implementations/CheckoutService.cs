using Kp.Shop.Core;
using Kp.Shop.Delivery.Services.Implementations;
using Kp.Shop.Loyalty.Services.Implementations;
using Kp.Shop.Sale.Contexts;
using Kp.Shop.Sale.Models.ApiDtos;
using Microsoft.Extensions.Logging;

namespace Kp.Shop.Sale.Services.Implementations;

public class CheckoutService(SaleContext saleContext, CustomerService customerService, DeliveryService deliveryService, ILogger<CheckoutService> logger)
{
    public async Task<OperationResult<ValidateShoppingCartResponse>> ValidateShoppingCart(ValidateShoppingCartRequest request)
    {
        logger.LogInformation("Проверили все что связано с продажами");

        var customer = await customerService.GetCustomer(request.CustomerId);

        var deliveryTotal = 0;

        foreach (var product in request.Items)
        {
            if (product.Delivery != null)
            {
                var deliverySubtotal = await deliveryService.CalculateDelivery(product.Delivery.Type, product.Delivery.Address);
                deliveryTotal += deliverySubtotal.Result;
            }
        }



        return new OperationResult<ValidateShoppingCartResponse>();
    }
}