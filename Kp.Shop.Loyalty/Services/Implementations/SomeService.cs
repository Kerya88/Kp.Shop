using Kp.Shop.Loyalty.Models.ApiDtos;

namespace Kp.Shop.Loyalty.Services.Implementations;

public class SomeService
{
    public Task<SomeApiDto> SomeGet()
    {
        try
        {
            return Task.FromResult(new SomeApiDto());
        }
        catch (Exception e)
        {
            return Task.FromException<SomeApiDto>(e);
        }
    }
}