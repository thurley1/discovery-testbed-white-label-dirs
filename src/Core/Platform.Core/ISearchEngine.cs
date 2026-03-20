namespace Platform.Core;

public interface ISearchEngine
{
    Task<IReadOnlyList<ContentItem>> SearchAsync(string query, Guid tenantId, CancellationToken ct = default);
    Task IndexAsync(ContentItem item, CancellationToken ct = default);
    Task RemoveFromIndexAsync(Guid contentId, CancellationToken ct = default);
}
