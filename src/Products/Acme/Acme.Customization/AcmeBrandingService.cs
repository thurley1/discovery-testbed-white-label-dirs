namespace Acme.Customization;

public class AcmeBrandingService
{
    private readonly AcmeThemeConfig _theme;

    public string CompanyName { get; } = "Acme Corporation";
    public string TagLine { get; set; } = "Quality products since 1952";
    public string SupportEmail { get; set; } = "support@acme.example.com";

    public AcmeBrandingService(AcmeThemeConfig theme)
    {
        _theme = theme;
    }

    public string GetWelcomeMessage(string userName)
    {
        return $"Welcome to {CompanyName}, {userName}! {TagLine}";
    }

    public string GetFooterHtml()
    {
        return $"<footer style='color:{_theme.PrimaryColor}'>&copy; {CompanyName}</footer>";
    }
}
