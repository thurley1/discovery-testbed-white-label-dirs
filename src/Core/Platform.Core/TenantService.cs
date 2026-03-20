namespace Platform.Core;

public class TenantService
{
    private readonly ITenantRepository _repository;

    public TenantService(ITenantRepository repository)
    {
        _repository = repository;
    }

    public async Task<Tenant?> ResolveBySubdomainAsync(string subdomain, CancellationToken ct = default)
    {
        return await _repository.GetBySubdomainAsync(subdomain, ct);
    }

    public async Task DeactivateAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _repository.GetByIdAsync(tenantId, ct);
        tenant?.Deactivate();
    }
}
