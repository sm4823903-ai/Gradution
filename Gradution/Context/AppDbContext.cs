using Gradution.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;

namespace Gradution.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

       
        public DbSet<User> Users { get; set; }
        public DbSet<Unit> Units { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

        }

        }

}
