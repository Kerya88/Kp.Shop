using Kp.Shop.Sale.Models.ApiDtos;
using Kp.Shop.Sale.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Kp.Shop.Sale.Controllers;

[ApiController]
[Route("api/sales/[controller]")]
public class CheckoutController(CheckoutService checkoutService, ILogger<CheckoutController> logger) : ControllerBase
{
    [HttpPost("validate")]
    public async Task<IActionResult> ValidateShoppingCart([FromBody] ValidateShoppingCartRequest request)
    {
        logger.LogInformation("Приняли запрос");

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await checkoutService.ValidateShoppingCart(request);

            return Ok(result);
        }
        catch (Exception e)
        {
            return Problem(e.ToString());
        }
    }
}