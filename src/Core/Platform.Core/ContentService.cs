namespace Platform.Core;

public class ContentService
{
    private readonly IContentRepository _repository;

    public ContentService(IContentRepository repository)
    {
        _repository = repository;
    }

    public async Task<ContentItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _repository.GetByIdAsync(id, ct);
    }

    public async Task<IReadOnlyList<ContentItem>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _repository.GetByTenantAsync(tenantId, ct);
    }
}
