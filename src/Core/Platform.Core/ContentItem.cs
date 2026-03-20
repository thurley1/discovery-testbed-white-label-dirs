namespace Platform.Core;

public class ContentItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public bool IsPublished()
    {
        return !string.IsNullOrWhiteSpace(Body) && !string.IsNullOrWhiteSpace(Title);
    }

    public string GetSummary(int maxLength = 200)
    {
        return Body.Length <= maxLength ? Body : Body[..maxLength] + "...";
    }
}
