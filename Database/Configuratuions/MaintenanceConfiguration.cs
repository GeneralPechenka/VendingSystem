using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class MaintenanceConfiguration : IEntityTypeConfiguration<Maintenance>
    {
        public void Configure(EntityTypeBuilder<Maintenance> builder)
        {
            builder.HasKey(m => m.Id);

            builder.HasOne(m => m.Vending)
                .WithMany(v => v.Maintenances)
                .HasForeignKey(m=>m.VendingId)
                .IsRequired();
            builder.HasOne(m => m.Employee)
                .WithMany(e => e.Maintenances)
                .HasForeignKey(m=>m.EmployeeId)
                .IsRequired();

            builder.HasIndex(m => m.VendingId);
            builder.HasIndex(m => m.EmployeeId);
            builder.HasIndex(m => m.Date);
        }
    }
}
