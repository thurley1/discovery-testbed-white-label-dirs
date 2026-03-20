using Platform.Core;

namespace Globex.Customization;

public class GlobexAnalyticsService
{
    public string TrackingId { get; set; } = "GLX-ANALYTICS-001";
    public bool EnableRealTime { get; set; } = true;
    public int RetentionDays { get; set; } = 90;

    public Task TrackContentViewAsync(ContentItem item, User viewer, CancellationToken ct = default)
    {
        // Stub: send analytics event for content view
        return Task.CompletedTask;
    }

    public Task<Dictionary<string, int>> GetViewCountsAsync(Guid tenantId, CancellationToken ct = default)
    {
        return Task.FromResult(new Dictionary<string, int>());
    }
}
