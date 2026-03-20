namespace Platform.Core;

public class Permission
{
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Scope { get; set; } = "tenant";
    public bool IsGlobal { get; set; }

    public bool Allows(string resource, string action)
    {
        return Resource == resource && Action == action;
    }

    public string ToKey()
    {
        return $"{Resource}:{Action}:{Scope}";
    }
}
