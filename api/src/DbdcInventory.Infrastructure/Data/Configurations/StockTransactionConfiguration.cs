using DbdcInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbdcInventory.Infrastructure.Data.Configurations;

public class StockTransactionConfiguration : IEntityTypeConfiguration<StockTransaction>
{
    public void Configure(EntityTypeBuilder<StockTransaction> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Reference).HasMaxLength(100);
        builder.Property(t => t.Notes).HasMaxLength(500);
        builder.Property(t => t.CreatedByUserId).IsRequired().HasMaxLength(450);

        builder.HasOne(t => t.Product)
               .WithMany()
               .HasForeignKey(t => t.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
