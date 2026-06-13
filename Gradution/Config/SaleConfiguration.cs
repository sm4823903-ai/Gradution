using Gradution.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Gradution.Config
{
    public class SaleConfiguration: IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Price)
                   .HasColumnType("decimal(18,2)");

            builder.HasOne(s => s.Unit)
                   .WithMany()
                   .HasForeignKey(s => s.UnitId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(s => s.Employee)
                   .WithMany(e => e.Sales)
                   .HasForeignKey(s => s.EmployeeId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
