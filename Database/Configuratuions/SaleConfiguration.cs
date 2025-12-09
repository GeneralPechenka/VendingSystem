using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class SaleConfiguration : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.HasKey(s => s.Id);

            builder.HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s=>s.ProductId)
                .IsRequired();
            builder.HasOne(s => s.PayType)
                .WithMany(p => p.Sales)
                .HasForeignKey(s=>s.PayTypeId)
                .IsRequired();
            builder.HasOne(s=>s.VendingMachine)
                .WithMany(v=>v.Sales)
                .HasForeignKey(s=>s.VendingId)
                .IsRequired();

            builder.HasIndex(s => s.Date);
            builder.HasIndex(s => s.VendingId);
            builder.HasIndex(s => s.ProductId);
        }
    }
}
