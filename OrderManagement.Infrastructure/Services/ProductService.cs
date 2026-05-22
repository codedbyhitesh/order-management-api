using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Data;

namespace OrderManagement.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly ITenantContext _tenant;
    private readonly IDistributedCache _cache;

    public ProductService(AppDbContext db, ITenantContext tenant, IDistributedCache cache)
    {
        _db = db;
        _tenant = tenant;
        _cache = cache;
    }

    public async Task<PagedResult<ProductResponse>> GetAllAsync(ProductQueryParams query)
    {
        var cacheKey = $"products:{_tenant.TenantId}:{query.Search}:{query.MinPrice}:{query.MaxPrice}:{query.SortBy}:{query.SortDesc}:{query.Page}:{query.PageSize}";

        var cached = await _cache.GetStringAsync(cacheKey);
        if (cached != null)
            return JsonSerializer.Deserialize<PagedResult<ProductResponse>>(cached)!;

        var q = _db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(p => p.Name.Contains(query.Search) || p.Description.Contains(query.Search));

        if (query.MinPrice.HasValue) q = q.Where(p => p.Price >= query.MinPrice);
        if (query.MaxPrice.HasValue) q = q.Where(p => p.Price <= query.MaxPrice);

        q = query.SortBy.ToLower() switch
        {
            "price" => query.SortDesc ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
            "stock" => query.SortDesc ? q.OrderByDescending(p => p.Stock) : q.OrderBy(p => p.Stock),
            _       => query.SortDesc ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name)
        };

        var totalCount = await q.CountAsync();
        var data = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.Stock))
            .ToListAsync();

        var result = new PagedResult<ProductResponse>
        {
            Data = data,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };

        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });

        return result;
    }

    public async Task<ProductResponse?> GetByIdAsync(Guid id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return null;
        return new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.Stock);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            TenantId = _tenant.TenantId
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        await InvalidateCacheAsync();
        return new ProductResponse(product.Id, product.Name, product.Description, product.Price, product.Stock);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await _db.Products.FindAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await InvalidateCacheAsync();
        return new ProductResponse(product.Id, product.Name, product.Description, product.Price, product.Stock);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _db.Products.FindAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");
        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await InvalidateCacheAsync();
    }

    private async Task InvalidateCacheAsync()
    {
        await _cache.RemoveAsync($"products:{_tenant.TenantId}");
    }
}
