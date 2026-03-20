namespace Platform.Data;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public void MarkUpdated(string updatedBy)
    {
        UpdatedAt = DateTime.UtcNow;
        CreatedBy = updatedBy;
    }
}
