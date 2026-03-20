using Platform.Core;

namespace Acme.Customization;

public class AcmeSearchProvider : ISearchEngine
{
    public int MaxResults { get; set; } = 50;
    public bool EnableFuzzyMatch { get; set; } = true;
    public string IndexName { get; set; } = "acme-content";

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
