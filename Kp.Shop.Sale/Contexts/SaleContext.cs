using Microsoft.EntityFrameworkCore;

namespace Kp.Shop.Sale.Contexts;

public class SaleContext(DbContextOptions<SaleContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("sale");
    }
}