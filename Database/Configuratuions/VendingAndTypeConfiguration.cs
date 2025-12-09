using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class VendingAndPayTypeConfiguration : IEntityTypeConfiguration<VendingAndPayTypes>
    {
        public void Configure(EntityTypeBuilder<VendingAndPayTypes> builder)
        {
            builder.HasKey(x => new {x.VendingId, x.PayTypeId});

            builder.HasOne(x => x.VendingMachine)
                .WithMany(x => x.VendingAndPayTypes)
                .HasForeignKey(x=>x.VendingId)
                .IsRequired();

            builder.HasOne(x => x.PayType)
                .WithMany(x => x.VendingAndPayTypes)
                .HasForeignKey(x=>x.PayTypeId)
                .IsRequired();
        }
    }
}
