using Kp.Shop.Loyalty.Contexts;
using Kp.Shop.Loyalty.Services;
using Kp.Shop.Loyalty.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kp.Shop.Loyalty;

public static class DependencyInjection
{
    public static void AddLoyaltyModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Shop");
        services.AddDbContext<LoyaltyContext>(o =>
        {
            o.UseNpgsql(connectionString, opt => { opt.MigrationsHistoryTable("__EFMigrationsHistory", "orders"); });
        });

        services.AddScoped<SomeService>();
        services.AddTransient<ISomeService, AnotherSomeService>();
    }
}