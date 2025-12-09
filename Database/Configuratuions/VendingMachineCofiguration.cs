using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations
{
    public class VendingMachineCofiguration : IEntityTypeConfiguration<VendingMachine>
    {
        public void Configure(EntityTypeBuilder<VendingMachine> builder)
        {
            builder.HasKey(x => x.InventaryNumber);
            builder.HasAlternateKey(x => x.SerialNumber);

            builder.Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.Model)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.MaintenanceTime)
                .IsRequired()
                .HasAnnotation("Range", new[] { 1, 20 });


            builder.Property(x => x.CheckInterval)
                .HasAnnotation("MinValue", 0);

            builder.Property(x => x.TotalIncome)
                .IsRequired()
                .HasPrecision(18, 2);

            // Enum преобразования
            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.HasOne(x => x.ProducerCountry)
                .WithMany(pc => pc.VendingMachines)
                .HasForeignKey(x=>x.ProducerCountryId)
                .IsRequired();

            builder.HasMany(x => x.Maintenances)
                .WithOne(m => m.Vending)
                .HasForeignKey(m=>m.VendingId)
                .IsRequired();
            builder.HasOne(x => x.Employee)
                .WithMany(e => e.VendingMachines)
                .HasForeignKey(x=>x.EmployeeId)
                .IsRequired();
            builder.HasMany(x => x.VendingAndPayTypes)
                .WithOne(t => t.VendingMachine)
                .HasForeignKey(x=>x.VendingId)
                .IsRequired();
            builder.HasMany(x => x.Sales)
                .WithOne(s => s.VendingMachine)
                .HasForeignKey(x=>x.VendingId)
                .IsRequired();

            builder.HasIndex(x=>x.LastCheckupDate);
            builder.HasIndex(x => x.NextMaintenanceDate);
            builder.HasIndex(x=>x.Status);
        }
    }

}
