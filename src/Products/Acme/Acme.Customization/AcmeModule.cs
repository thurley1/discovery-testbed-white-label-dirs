namespace Acme.Customization;

public class AcmeModule
{
    public string ModuleName { get; } = "Acme.Customization";
    public string Version { get; } = "1.0.0";
    public string TenantIdentifier { get; } = "acme";

    public void RegisterServices()
    {
        // Stub: register Acme-specific services in DI container
    }

    public bool IsCompatible(string platformVersion)
    {
        return platformVersion.StartsWith("10.");
    }
}
