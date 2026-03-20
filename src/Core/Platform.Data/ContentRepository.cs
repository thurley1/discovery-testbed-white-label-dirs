using Platform.Core;

namespace Platform.Data;

public class ContentRepository : IContentRepository
{
    private readonly PlatformDbContext _context;

    public ContentRepository(PlatformDbContext context)
    {
        _context = context;
    }

    public Task<ContentItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var item = _context.ContentItems.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(item);
    }

    public Task<IReadOnlyList<ContentItem>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        IReadOnlyList<ContentItem> items = _context.ContentItems.ToList();
        return Task.FromResult(items);
    }

    public Task AddAsync(ContentItem item, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task SaveAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct).ContinueWith(_ => { }, ct);
    }
}
