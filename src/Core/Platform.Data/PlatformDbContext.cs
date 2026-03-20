using Platform.Core;

namespace Platform.Data;

public class PlatformDbContext
{
    public string ConnectionString { get; }
    public string Schema { get; } = "platform";

    public PlatformDbContext(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // Stub: EF Core SaveChangesAsync
        return Task.FromResult(0);
    }

    public IQueryable<ContentItem> ContentItems => Enumerable.Empty<ContentItem>().AsQueryable();
    public IQueryable<Tenant> Tenants => Enumerable.Empty<Tenant>().AsQueryable();
}
