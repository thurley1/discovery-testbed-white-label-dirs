namespace Platform.Core;

public class SearchService
{
    private readonly ISearchEngine _engine;

    public SearchService(ISearchEngine engine)
    {
        _engine = engine;
    }

    public async Task<IReadOnlyList<ContentItem>> SearchAsync(string query, Guid tenantId, CancellationToken ct = default)
    {
        return await _engine.SearchAsync(query, tenantId, ct);
    }

    public async Task IndexAsync(ContentItem item, CancellationToken ct = default)
    {
        await _engine.IndexAsync(item, ct);
    }
}
