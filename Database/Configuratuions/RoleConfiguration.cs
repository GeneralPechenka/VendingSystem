using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(r => r.Id);
            builder.HasAlternateKey(r => r.Name);

            builder.HasMany(r=>r.Employees)
                .WithOne(r => r.Role)
                .HasForeignKey(r=>r.RoleId)
                .IsRequired();
        }
    }
}
