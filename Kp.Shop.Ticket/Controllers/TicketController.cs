using Kp.Shop.Ticket.Models.ApiDtos;
using Kp.Shop.Ticket.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Kp.Shop.Ticket.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController(TicketService ticketService, ILogger<TicketController> logger) : ControllerBase
{
    [HttpPost("redeem")]
    public async Task<IActionResult> Redeem([FromBody] RedeemRequest request)
    {
        logger.LogInformation("Приняли запрос");

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _ = Task.Run(async () => await ticketService.Redeem(request));

            return Accepted();
        }
        catch (Exception e)
        {
            return Problem(e.ToString());
        }
    }
}