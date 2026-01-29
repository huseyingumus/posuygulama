using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pos.Domain.Entities;

namespace Pos.Data.Configurations;

public sealed class OrderConfig : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders");
        b.HasKey(x => x.Id);

        b.Property(x => x.OrderNo).IsRequired();
        b.HasIndex(x => x.OrderNo);

        b.Property(x => x.Note).HasMaxLength(500);      // string null olabilir/olmayabilir - entity’de string, istersen string?
        b.Property(x => x.AreaName).HasMaxLength(100);
        b.Property(x => x.TableName).HasMaxLength(50);

        b.Property(x => x.SubTotal).HasPrecision(18, 2);
        b.Property(x => x.Total).HasPrecision(18, 2);

        b.HasMany(x => x.Items)
         .WithOne(x => x.Order)
         .HasForeignKey(x => x.OrderId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(x => x.Payments)
         .WithOne(x => x.Order)
         .HasForeignKey(x => x.OrderId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
