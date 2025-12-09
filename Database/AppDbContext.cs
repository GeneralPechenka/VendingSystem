using Database.Configurations;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Database
{
    public class AppDbContext : DbContext
    {

        public DbSet<VendingMachine> Vendings { get; set; }
        public DbSet<ProducerCountry> ProducerCountries { get; set; }
        public DbSet<VendingAndPayTypes> VendingAndPayTypes { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<PayType> PayTypes { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Product> Products { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected AppDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information)
                          .EnableSensitiveDataLogging();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new VendingMachineCofiguration());
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceConfiguration());
            modelBuilder.ApplyConfiguration(new PayTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProducerCountryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new SaleConfiguration());
            modelBuilder.ApplyConfiguration(new VendingAndPayTypeConfiguration());
            modelBuilder.Entity<VendingMachine>()
                .HasCheckConstraint("CK_VendingMachine_Resource", "\"Resource\" > 0");

            modelBuilder.Entity<VendingMachine>()
                .HasCheckConstraint("CK_VendingMachine_MaintenanceTime", "\"MaintenanceTime\" BETWEEN 1 AND 20");

            modelBuilder.Entity<VendingMachine>()
                .HasCheckConstraint("CK_VendingMachine_CheckInterval", "\"CheckInterval\" >= 0");

            modelBuilder.HasPostgresExtension("uuid-ossp");
        }
    }
}
