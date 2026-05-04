using Microsoft.EntityFrameworkCore;

namespace Kp.Shop.Loyalty.Contexts;

public class LoyaltyContext(DbContextOptions<LoyaltyContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("loyalty");
    }
}