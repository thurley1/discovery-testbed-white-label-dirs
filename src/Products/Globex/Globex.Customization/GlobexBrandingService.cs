namespace Globex.Customization;

public class GlobexBrandingService
{
    private readonly GlobexThemeConfig _theme;

    public string CompanyName { get; } = "Globex Corporation";
    public string TagLine { get; set; } = "Powering global commerce";
    public string SupportEmail { get; set; } = "help@globex.example.com";

    public GlobexBrandingService(GlobexThemeConfig theme)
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
