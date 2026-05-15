using Microsoft.EntityFrameworkCore;

namespace Kp.Shop.Delivery.Contexts;

public class DeliveryContext(DbContextOptions<DeliveryContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("delivery");
    }
}