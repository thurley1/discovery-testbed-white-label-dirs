namespace Platform.Core;

public interface IContentRepository
{
    Task<ContentItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ContentItem>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task AddAsync(ContentItem item, CancellationToken ct = default);
    Task SaveAsync(CancellationToken ct = default);
}
