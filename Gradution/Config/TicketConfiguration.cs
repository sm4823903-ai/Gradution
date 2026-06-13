using Gradution.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Gradution.Config
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Problem)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(t => t.Status)
                   .HasMaxLength(50);

            builder.HasOne(t => t.Unit)
                   .WithMany(u => u.Tickets)
                   .HasForeignKey(t => t.UnitId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
