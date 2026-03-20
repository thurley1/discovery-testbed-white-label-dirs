using Platform.Core;

namespace Initech.Customization;

public class InitechSearchProvider : ISearchEngine
{
    public int MaxResults { get; set; } = 25;
    public bool EnableFuzzyMatch { get; set; } = true;
    public string IndexName { get; set; } = "initech-content";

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
