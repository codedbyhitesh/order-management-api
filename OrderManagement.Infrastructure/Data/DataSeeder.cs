using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var tenantId = Guid.Parse("fe4d6d27-06eb-4af1-9b3d-5fdb6686a34e");

        // Seed Admin user
        if (!await db.Users.AnyAsync(u => u.Email == "admin@example.com"))
        {
            db.Users.Add(new User
            {
                FullName = "Admin User",
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                TenantId = tenantId
            });
        }

        // Seed Products
        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 50, TenantId = tenantId },
                new Product { Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 200, TenantId = tenantId },
                new Product { Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 150, TenantId = tenantId }
            );
        }

        await db.SaveChangesAsync();
    }
}
