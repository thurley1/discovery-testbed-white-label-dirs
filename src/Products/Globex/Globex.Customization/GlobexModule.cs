namespace Globex.Customization;

public class GlobexModule
{
    public string ModuleName { get; } = "Globex.Customization";
    public string Version { get; } = "1.0.0";
    public string TenantIdentifier { get; } = "globex";

    public void RegisterServices()
    {
        // Stub: register Globex-specific services in DI container
    }

    public bool IsCompatible(string platformVersion)
    {
        return platformVersion.StartsWith("10.");
    }
}
