using Platform.Core;

namespace Platform.Data;

public class TenantRepository : ITenantRepository
{
    private readonly PlatformDbContext _context;

    public TenantRepository(PlatformDbContext context)
    {
        _context = context;
    }

    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = _context.Tenants.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(tenant);
    }

    public Task<Tenant?> GetBySubdomainAsync(string subdomain, CancellationToken ct = default)
    {
        var tenant = _context.Tenants.FirstOrDefault(t => t.Subdomain == subdomain);
        return Task.FromResult(tenant);
    }

    public Task<IReadOnlyList<Tenant>> GetAllActiveAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Tenant> tenants = _context.Tenants.Where(t => t.IsActive).ToList();
        return Task.FromResult(tenants);
    }

    public Task SaveAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct).ContinueWith(_ => { }, ct);
    }
}
