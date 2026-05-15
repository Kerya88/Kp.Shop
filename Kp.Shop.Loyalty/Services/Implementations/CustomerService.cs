using Kp.Shop.Core;
using Kp.Shop.Loyalty.Contexts;
using Kp.Shop.Loyalty.Models.Entities;
using Microsoft.Extensions.Logging;

namespace Kp.Shop.Loyalty.Services.Implementations;

public class CustomerService(ILoyaltyProvider loyaltyProvider, LoyaltyContext salesContext, ILogger<CustomerService> logger)
{
    public async Task<OperationResult<Customer>> GetCustomer(long customerId)
    {
        logger.LogInformation("Получили профиль покупателя");

        return new OperationResult<Customer>();
    }
}