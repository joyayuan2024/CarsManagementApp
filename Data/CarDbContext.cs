using Microsoft.EntityFrameworkCore;
using CarsManagementApp.Models;

namespace CarsManagementApp.Data
{
    public class CarDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Using SQL Server LocalDB
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=CarsManagementDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Car entity
            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasKey(e => e.CarId);
                entity.Property(e => e.VIN).IsRequired();
                entity.Property(e => e.Make).IsRequired();
                entity.Property(e => e.Model).IsRequired();
                entity.HasIndex(e => e.VIN).IsUnique();
            });

            // Seed initial data with STATIC dates (not DateTime.Now)
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    CarId = 1,
                    VIN = "1HGBH41JXMN109186",
                    Make = "Toyota",
                    Model = "Camry",
                    Year = 2023,
                    Price = 28500.00m,
                    Color = "Silver",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 1, 15, 10, 0, 0)  // Static date
                },
                new Car
                {
                    CarId = 2,
                    VIN = "2HGFG12889H543210",
                    Make = "Honda",
                    Model = "Accord",
                    Year = 2022,
                    Price = 26800.00m,
                    Color = "Black",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 2, 10, 14, 30, 0)  // Static date
                },
                new Car
                {
                    CarId = 3,
                    VIN = "3VWFE21C04M000001",
                    Make = "Ford",
                    Model = "Mustang",
                    Year = 2024,
                    Price = 45000.00m,
                    Color = "Red",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 3, 5, 9, 15, 0)  // Static date
                }
            );
        }
    }
}