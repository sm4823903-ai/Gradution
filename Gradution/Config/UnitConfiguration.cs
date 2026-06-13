using Gradution.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Gradution.Config
{
    public class UnitConfiguration: IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Location)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(u => u.Status)
                   .HasMaxLength(50);

            builder.HasOne(u => u.Owner)
                   .WithMany(o => o.Units)
                   .HasForeignKey(u => u.OwnerId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
