namespace Platform.Core;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public Dictionary<string, string> Settings { get; set; } = new();

    public string GetSetting(string key, string defaultValue = "")
    {
        return Settings.TryGetValue(key, out var value) ? value : defaultValue;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
