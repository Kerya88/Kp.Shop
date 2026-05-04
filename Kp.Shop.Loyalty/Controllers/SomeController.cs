using Kp.Shop.Loyalty.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kp.Shop.Loyalty.Controllers;

[ApiController]
[Route("api/loyalty/[controller]")]
public class SomeController(SomeService someService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> SomeGet()
    {
        try
        {
            var result = await someService.SomeGet();

            return Ok(result);
        }
        catch (Exception e)
        {
            return Problem(e.ToString());
        }
    }
}