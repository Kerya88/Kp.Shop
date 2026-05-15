using Microsoft.EntityFrameworkCore;

namespace Kp.Shop.Ticket.Contexts;

public class TicketContext(DbContextOptions<TicketContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("ticket");
    }
}