using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Infrastructure.Data;
using OrderManagement.Infrastructure.Services;
using Microsoft.Extensions.Caching.Distributed;

namespace OrderManagement.Tests;

public class ProductServiceTests
{
    private readonly AppDbContext _db;
    private readonly Mock<ITenantContext> _tenantMock;
    private readonly Mock<IDistributedCache> _cacheMock;
    private readonly ProductService _service;
    private readonly Guid _tenantId = Guid.NewGuid();

    public ProductServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _tenantMock = new Mock<ITenantContext>();
        _tenantMock.Setup(t => t.TenantId).Returns(_tenantId);

        _cacheMock = new Mock<IDistributedCache>();
        _cacheMock.Setup(c => c.GetAsync(It.IsAny<string>(), default))
                  .ReturnsAsync((byte[]?)null);

        _db = new AppDbContext(options, _tenantMock.Object);
        _service = new ProductService(_db, _tenantMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct()
    {
        var request = new CreateProductRequest("Laptop", "Good laptop", 999.99m, 10);
        var result = await _service.CreateAsync(request);

        result.Should().NotBeNull();
        result.Name.Should().Be("Laptop");
        result.Price.Should().Be(999.99m);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ShouldReturnNull()
    {
        var result = await _service.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WhenProductNotFound_ShouldThrow()
    {
        var act = async () => await _service.DeleteAsync(Guid.NewGuid());
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_WhenProductNotFound_ShouldThrow()
    {
        var act = async () => await _service.UpdateAsync(Guid.NewGuid(), new UpdateProductRequest("X", "Y", 1, 1));
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
