using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class PayTypeConfiguration : IEntityTypeConfiguration<PayType>
    {
        public void Configure(EntityTypeBuilder<PayType> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasAlternateKey(x => x.Name);

            builder.HasMany(x => x.VendingAndPayTypes)
                .WithOne(v => v.PayType)
                .HasForeignKey(x=>x.PayTypeId)
                .IsRequired();
            builder.HasMany(x => x.Sales)
                .WithOne(s => s.PayType)
                .HasForeignKey(x=>x.PayTypeId)
                .IsRequired();
        }
    }
}
