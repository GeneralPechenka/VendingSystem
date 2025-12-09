using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class ProducerCountryConfiguration : IEntityTypeConfiguration<ProducerCountry>
    {
        public void Configure(EntityTypeBuilder<ProducerCountry> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired();

            builder.HasMany(c => c.VendingMachines)
                .WithOne(v => v.ProducerCountry)
                .HasForeignKey(c=>c.ProducerCountryId)
                .IsRequired();
        }
    }
}
