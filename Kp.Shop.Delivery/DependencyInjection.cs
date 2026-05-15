using Kp.Shop.Delivery.Contexts;
using Kp.Shop.Delivery.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kp.Shop.Delivery;

public static class DependencyInjection
{
    public static void AddDeliveryModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Shop");
        services.AddDbContext<DeliveryContext>(o =>
        {
            o.UseNpgsql(connectionString, opt => { opt.MigrationsHistoryTable("__EFMigrationsHistory", "delivery"); });
        });

        services.AddScoped<DeliveryService>();
    }
}