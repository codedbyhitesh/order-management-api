using Microsoft.AspNetCore.Http;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Infrastructure.Services;

public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid TenantId
    {
        get
        {
            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-ID"].FirstOrDefault();
            if (Guid.TryParse(header, out var tenantId))
                return tenantId;
            return Guid.Empty; 
        }
    }
}
