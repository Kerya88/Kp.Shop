using Kp.Shop.Ticket.Models.ApiDtos;
using Microsoft.Extensions.Logging;

namespace Kp.Shop.Ticket.Services.Implementations;

public class TicketService(ILogger<TicketService> logger)
{
    public async Task Redeem(RedeemRequest request)
    {
        logger.LogInformation("Выполнили операцию асинхронно");
    }
}