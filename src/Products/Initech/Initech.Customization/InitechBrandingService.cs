namespace Initech.Customization;

public class InitechBrandingService
{
    private readonly InitechThemeConfig _theme;

    public string CompanyName { get; } = "Initech";
    public string TagLine { get; set; } = "Is this good for the company?";
    public string SupportEmail { get; set; } = "tps-reports@initech.example.com";

    public InitechBrandingService(InitechThemeConfig theme)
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
