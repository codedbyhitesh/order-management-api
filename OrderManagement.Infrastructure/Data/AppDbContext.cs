using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    private readonly Guid _tenantId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantId = tenantContext.TenantId;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>().HasQueryFilter(x => x.TenantId == _tenantId && !x.IsDeleted);
        builder.Entity<Product>().HasQueryFilter(x => x.TenantId == _tenantId && !x.IsDeleted);
        builder.Entity<Order>().HasQueryFilter(x => x.TenantId == _tenantId && !x.IsDeleted);
        builder.Entity<OrderItem>().HasQueryFilter(x => x.TenantId == _tenantId && !x.IsDeleted);

        base.OnModelCreating(builder);
    }
}
