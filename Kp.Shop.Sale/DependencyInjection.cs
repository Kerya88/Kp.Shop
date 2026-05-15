using Kp.Shop.Sale.Contexts;
using Kp.Shop.Sale.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kp.Shop.Sale;

public static class DependencyInjection
{
    public static void AddSalesModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Shop");
        services.AddDbContext<SaleContext>(o =>
        {
            o.UseNpgsql(connectionString, opt => { opt.MigrationsHistoryTable("__EFMigrationsHistory", "sale"); });
        });

        services.AddScoped<CheckoutService>();
    }
}