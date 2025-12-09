using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasAlternateKey(e => e.Email);

            builder.Property(e=>e.Fullname).IsRequired();
            builder.Property(e => e.PasswordHash).IsRequired();

            builder.HasMany(e => e.VendingMachines)
                .WithOne(v => v.Employee)
                .HasForeignKey(e=>e.EmployeeId)
                .IsRequired();
            builder.HasMany(e=>e.Maintenances)
                .WithOne(m=>m.Employee)
                .HasForeignKey(m=>m.EmployeeId)
                .IsRequired()
                .IsRequired();
            builder.HasOne(e => e.Role)
                .WithMany(r => r.Employees)
                .HasForeignKey(r=>r.RoleId)
                .IsRequired();
            
            builder.HasIndex(e => e.RoleId);
        }
    }
}
