using Kp.Shop.Core;
using Kp.Shop.Delivery.Contexts;
using Kp.Shop.Delivery.Models.Enums;
using Microsoft.Extensions.Logging;

namespace Kp.Shop.Delivery.Services.Implementations;

public class DeliveryService(DeliveryContext deliveryContext, ILogger<DeliveryService> logger)
{
    public async Task<OperationResult<int>> CalculateDelivery(DeliveryType deliveryType, string address)
    {
        logger.LogInformation("Рассчитали стоимость доставки");

        return new OperationResult<int>();
    }
}