namespace Platform.Data;

public class AuditInfo
{
    public Guid EntityId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static AuditInfo Create(Guid entityId, string entityType, string action, string performedBy)
    {
        return new AuditInfo
        {
            EntityId = entityId,
            EntityType = entityType,
            Action = action,
            PerformedBy = performedBy
        };
    }

    public string ToLogEntry()
    {
        return $"[{Timestamp:u}] {Action} on {EntityType}/{EntityId} by {PerformedBy}";
    }
}
