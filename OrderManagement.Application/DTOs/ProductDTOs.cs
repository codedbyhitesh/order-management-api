namespace OrderManagement.Application.DTOs;

public record ProductResponse(Guid Id, string Name, string Description, decimal Price, int Stock);
public record CreateProductRequest(string Name, string Description, decimal Price, int Stock);
public record UpdateProductRequest(string Name, string Description, decimal Price, int Stock);

public class ProductQueryParams
{
    public string? Search { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "Name";
    public bool SortDesc { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
