namespace OrderManagement.Application.Interfaces;

public interface ITenantContext
{
    Guid TenantId { get; }
}
