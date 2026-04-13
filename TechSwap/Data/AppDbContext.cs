using Microsoft.EntityFrameworkCore;
using System;
using TechSwapApp.Models;

namespace TechSwapApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Credit> Credits { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relaties
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Review)
                .WithOne(r => r.Order)
                .HasForeignKey<Review>(r => r.OrderId);

            modelBuilder.Entity<Credit>()
                .HasOne(c => c.FromUser)
                .WithMany(u => u.CreditsSent)
                .HasForeignKey(c => c.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Credit>()
                .HasOne(c => c.ToUser)
                .WithMany(u => u.CreditsReceived)
                .HasForeignKey(c => c.ToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Orders)
                .WithOne(o => o.Product)
                .HasForeignKey(o => o.ProductId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Products)
                .WithOne(p => p.Technician)
                .HasForeignKey(p => p.TechnicianId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.Buyer)
                .HasForeignKey(o => o.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // Seed data
            // =========================

            // Rollen
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Technician" },
                new Role { RoleId = 2, RoleName = "Buyer" },
                new Role { RoleId = 3, RoleName = "Inspector" }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "tech_john", Email = "john@techswap.com", PasswordHash = "hashedpw1", FullName = "John Doe", RoleId = 1, SwapCreditsBalance = 100 },
                new User { UserId = 2, Username = "buyer_anna", Email = "anna@techswap.com", PasswordHash = "hashedpw2", FullName = "Anna Smith", RoleId = 2, SwapCreditsBalance = 50 },
                new User { UserId = 3, Username = "insp_mike", Email = "mike@techswap.com", PasswordHash = "hashedpw3", FullName = "Mike Inspector", RoleId = 3 }
            );

            // Products
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, TechnicianId = 1, Title = "Vintage Game Console", Category = "Gaming", TechnicalDescription = "Repaired classic console", ConditionStatus = "Refurbished", BatteryCondition = "N/A", RepairTimeDays = 3, PriceSwapCredits = 20, Stock = 2, InspectionStatus = "Approved" },
                new Product { ProductId = 2, TechnicianId = 1, Title = "Laptop XYZ", Category = "Computer", TechnicalDescription = "Replaced SSD and battery", ConditionStatus = "Refurbished", BatteryCondition = "Good", RepairTimeDays = 5, PriceSwapCredits = 50, Stock = 1, InspectionStatus = "Pending" }
            );

            // Orders
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, ProductId = 1, BuyerId = 2, TechnicianId = 1, TotalSwapCredits = 20, Status = "In Revision", CreatedAt = DateTime.Now }
            );

            // Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review { ReviewId = 1, OrderId = 1, BuyerId = 2, TechnicianId = 1, Rating = 5, TechnicalReview = "Console works perfectly", CreatedAt = DateTime.Now }
            );

            // Credits
            modelBuilder.Entity<Credit>().HasData(
                new Credit { CreditId = 1, FromUserId = 2, ToUserId = 1, Amount = 20, Reason = "Order payment", CreatedAt = DateTime.Now }
            );

            // Notifications
            modelBuilder.Entity<Notification>().HasData(
                new Notification { NotificationId = 1, UserId = 1, Title = "New Order", Message = "You received a new order for Vintage Game Console", IsRead = false, CreatedAt = DateTime.Now }
            );
        }
    }
}