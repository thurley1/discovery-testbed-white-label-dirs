using Platform.Core;

namespace Globex.Customization;

public class GlobexSearchProvider : ISearchEngine
{
    public int MaxResults { get; set; } = 100;
    public bool EnableFuzzyMatch { get; set; } = false;
    public string IndexName { get; set; } = "globex-content";

    public Task<IReadOnlyList<ContentItem>> SearchAsync(string query, Guid tenantId, CancellationToken ct = default)
    {
        IReadOnlyList<ContentItem> results = [];
        return Task.FromResult(results);
    }

    public Task IndexAsync(ContentItem item, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task RemoveFromIndexAsync(Guid contentId, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }
}
