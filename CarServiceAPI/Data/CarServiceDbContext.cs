using Microsoft.EntityFrameworkCore;
using CarServiceAPI.Models;

namespace CarServiceAPI.Data
{
    public class CarServiceDbContext : DbContext
    {
        public CarServiceDbContext(DbContextOptions<CarServiceDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<ServiceAlert> ServiceAlerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure unique constraint for NumberPlate
            modelBuilder.Entity<Car>()
                .HasIndex(c => c.NumberPlate)
                .IsUnique();

            // Configure unique constraint for User Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configure unique constraint for Owner Email
            modelBuilder.Entity<Owner>()
                .HasIndex(o => o.Email)
                .IsUnique();

            // Configure relationships
            modelBuilder.Entity<Car>()
                .HasOne(c => c.User)
                .WithMany(u => u.Cars)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Owner)
                .WithMany(o => o.Cars)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServiceAlert>()
                .HasOne(sa => sa.Car)
                .WithMany()
                .HasForeignKey(sa => sa.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Owner
            modelBuilder.Entity<Owner>().HasData(
                new Owner
                {
                    OwnerId = 1,
                    Name = "Fleet Owner",
                    Email = "owner@carservice.com",
                    PhoneNumber = "1234567890",
                    CompanyName = "Car Service Management Ltd",
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                }
            );

            // Seed sample users (first 10 for demo)
            var users = new List<User>();
            for (int i = 1; i <= 10; i++)
            {
                users.Add(new User
                {
                    UserId = i,
                    Name = $"User {i}",
                    Email = $"user{i}@example.com",
                    PhoneNumber = $"555000{i:D4}",
                    Address = $"Address {i}, City, State",
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                });
            }
            modelBuilder.Entity<User>().HasData(users);

            // Seed sample cars (first 10 for demo)
            var cars = new List<Car>();
            var random = new Random(123); // Fixed seed for consistent data
            for (int i = 1; i <= 10; i++)
            {
                var km = random.Next(0, 1500); // Random km between 0-1500
                cars.Add(new Car
                {
                    CarId = i,
                    NumberPlate = $"CAR{i:D3}",
                    CurrentKilometers = km,
                    LastServiceDate = DateTime.UtcNow.AddDays(-random.Next(1, 100)),
                    NextServiceKm = ((km / 1000) + 1) * 1000, // Next service milestone
                    IsAlertSent = km >= 900,
                    UserId = i, // Each car assigned to different user
                    OwnerId = 1,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                });
            }
            modelBuilder.Entity<Car>().HasData(cars);
        }
    }
}