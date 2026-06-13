using Gradution.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradution.Config
{
    public class InvoiceConfiguration: IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Amount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.Status)
                   .HasMaxLength(50);

            builder.HasOne(i => i.Ticket)
                   .WithOne()
                   .HasForeignKey<Invoice>(i => i.TicketId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
