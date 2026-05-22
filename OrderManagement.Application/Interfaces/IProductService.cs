using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductResponse>> GetAllAsync(ProductQueryParams query);
    Task<ProductResponse?> GetByIdAsync(Guid id);
    Task<ProductResponse> CreateAsync(CreateProductRequest request);
    Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request);
    Task DeleteAsync(Guid id);
}
