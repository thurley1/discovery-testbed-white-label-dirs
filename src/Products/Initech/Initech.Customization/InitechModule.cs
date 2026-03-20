namespace Initech.Customization;

public class InitechModule
{
    public string ModuleName { get; } = "Initech.Customization";
    public string Version { get; } = "1.0.0";
    public string TenantIdentifier { get; } = "initech";

    public void RegisterServices()
    {
        // Stub: register Initech-specific services in DI container
    }

    public bool IsCompatible(string platformVersion)
    {
        return platformVersion.StartsWith("10.");
    }
}
