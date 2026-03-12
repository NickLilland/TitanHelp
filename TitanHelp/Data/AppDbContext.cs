using Microsoft.EntityFrameworkCore;
using TitanHelp.Models;

namespace TitanHelp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; }
    }
}