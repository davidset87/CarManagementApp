using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CarManagementApp.Models;

namespace CarManagementApp.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<Car> Cars { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        
        private string DbPath { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, "cars.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                options.UseSqlite($"Data Source={DbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Manufacturer>()
                .OwnsOne(m => m.Address);
            
            modelBuilder.Entity<Car>()
                .HasOne(c => c.Manufacturer)
                .WithMany(m => m.Cars)
                .HasForeignKey(c => c.ManufacturerId);
            
            modelBuilder.Entity<Manufacturer>()
                .HasData(
                    new Manufacturer()
                    {
                        Id = 1,
                        Name = "Toyota",
                        TaxId = "123456789",
                        RegistrationNumber = "REG123456"
                    },
                    new Manufacturer()
                    {
                        Id = 2,
                        Name = "Ford",
                        TaxId = "987654321",
                        RegistrationNumber = "REG654321"
                    },
                    new Manufacturer()
                    {
                        Id = 3,
                        Name = "BMW",
                        TaxId = "456789123",
                        RegistrationNumber = "REG789123"
                    },
                    new Manufacturer()
                    {
                        Id = 4,
                        Name = "Mercedes",
                        TaxId = "789123456",
                        RegistrationNumber = "REG456789"
                    },
                    new Manufacturer()
                    {
                        Id = 5,
                        Name = "Audi",
                        TaxId = "321654987",
                        RegistrationNumber = "REG987654"
                    }
                );
            
            modelBuilder.Entity<Car>().HasData(
                new Car()
                {
                    Id = 1,
                    Model = "Corolla",
                    ManufacturerName = "Toyota",
                    EngineCapacity = 1.8,
                    HorsePower = 140,
                    EngineType = "Gasoline",
                    LicensePlate = "ABC123",
                    Owner = "John Doe",
                    Priority = Priority.Normal,
                    Created = new DateTime(2024, 1, 15),
                    ManufacturerId = 1
                },
                new Car()
                {
                    Id = 2,
                    Model = "Focus",
                    ManufacturerName = "Ford",
                    EngineCapacity = 2.0,
                    HorsePower = 160,
                    EngineType = "Diesel",
                    LicensePlate = "DEF456",
                    Owner = "Jane Smith",
                    Priority = Priority.High,
                    Created = new DateTime(2024, 2, 20),
                    ManufacturerId = 2
                },
                new Car()
                {
                    Id = 3,
                    Model = "320i",
                    ManufacturerName = "BMW",
                    EngineCapacity = 2.0,
                    HorsePower = 184,
                    EngineType = "Gasoline",
                    LicensePlate = "GHI789",
                    Owner = "Robert Johnson",
                    Priority = Priority.Normal,
                    Created = new DateTime(2024, 3, 10),
                    ManufacturerId = 3
                },
                new Car()
                {
                    Id = 4,
                    Model = "C-Class",
                    ManufacturerName = "Mercedes",
                    EngineCapacity = 2.0,
                    HorsePower = 255,
                    EngineType = "Gasoline",
                    LicensePlate = "JKL012",
                    Owner = "Sarah Wilson",
                    Priority = Priority.Low,
                    Created = new DateTime(2024, 4, 5),
                    ManufacturerId = 4
                },
                new Car()
                {
                    Id = 5,
                    Model = "A4",
                    ManufacturerName = "Audi",
                    EngineCapacity = 2.0,
                    HorsePower = 201,
                    EngineType = "Gasoline",
                    LicensePlate = "MNO345",
                    Owner = "Michael Brown",
                    Priority = Priority.Normal,
                    Created = new DateTime(2024, 5, 12),
                    ManufacturerId = 5
                },
                new Car()
                {
                    Id = 6,
                    Model = "RAV4",
                    ManufacturerName = "Toyota",
                    EngineCapacity = 2.5,
                    HorsePower = 203,
                    EngineType = "Hybrid",
                    LicensePlate = "PQR678",
                    Owner = "Emily Davis",
                    Priority = Priority.High,
                    Created = new DateTime(2024, 6, 18),
                    ManufacturerId = 1
                },
                new Car()
                {
                    Id = 7,
                    Model = "Mustang",
                    ManufacturerName = "Ford",
                    EngineCapacity = 5.0,
                    HorsePower = 450,
                    EngineType = "Gasoline",
                    LicensePlate = "STU901",
                    Owner = "David Miller",
                    Priority = Priority.Urgent,
                    Created = new DateTime(2024, 7, 22),
                    ManufacturerId = 2
                },
                new Car()
                {
                    Id = 8,
                    Model = "X5",
                    ManufacturerName = "BMW",
                    EngineCapacity = 3.0,
                    HorsePower = 335,
                    EngineType = "Diesel",
                    LicensePlate = "VWX234",
                    Owner = "Lisa Taylor",
                    Priority = Priority.Normal,
                    Created = new DateTime(2024, 8, 30),
                    ManufacturerId = 3
                },
                new Car()
                {
                    Id = 9,
                    Model = "E-Class",
                    ManufacturerName = "Mercedes",
                    EngineCapacity = 3.0,
                    HorsePower = 362,
                    EngineType = "Gasoline",
                    LicensePlate = "YZA567",
                    Owner = "Thomas Anderson",
                    Priority = Priority.High,
                    Created = new DateTime(2024, 9, 14),
                    ManufacturerId = 4
                },
                new Car()
                {
                    Id = 10,
                    Model = "Q5",
                    ManufacturerName = "Audi",
                    EngineCapacity = 2.0,
                    HorsePower = 261,
                    EngineType = "Gasoline",
                    LicensePlate = "BCD890",
                    Owner = "Jennifer White",
                    Priority = Priority.Normal,
                    Created = new DateTime(2024, 10, 25),
                    ManufacturerId = 5
                },
                new Car()
                {
                    Id = 11,
                    Model = "Camry",
                    ManufacturerName = "Toyota",
                    EngineCapacity = 2.5,
                    HorsePower = 203,
                    EngineType = "Hybrid",
                    LicensePlate = "EFG123",
                    Owner = "Christopher Lee",
                    Priority = Priority.Normal,
                    Created = new DateTime(2024, 11, 5),
                    ManufacturerId = 1
                }
            );
            
            modelBuilder.Entity<Manufacturer>()
                .OwnsOne(m => m.Address)
                .HasData(
                    new { ManufacturerId = 1, City = "Toyota City", Street = "1 Toyota-cho", PostalCode = "471-8571", Region = "Aichi" },
                    new { ManufacturerId = 2, City = "Dearborn", Street = "1 American Road", PostalCode = "48126", Region = "Michigan" },
                    new { ManufacturerId = 3, City = "Munich", Street = "Petuelring 130", PostalCode = "80809", Region = "Bavaria" },
                    new { ManufacturerId = 4, City = "Stuttgart", Street = "Mercedesstraße 120", PostalCode = "70372", Region = "Baden-Württemberg" },
                    new { ManufacturerId = 5, City = "Ingolstadt", Street = "Auto-Union-Straße 1", PostalCode = "85045", Region = "Bavaria" }
                );
            
            modelBuilder.Entity<Car>()
                .Property(c => c.ManufacturerId)
                .HasDefaultValue(1);
            
            modelBuilder.Entity<Car>()
                .Property(c => c.Created)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}