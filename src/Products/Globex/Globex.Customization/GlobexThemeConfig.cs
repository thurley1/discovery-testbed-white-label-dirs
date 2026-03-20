namespace Globex.Customization;

public class GlobexThemeConfig
{
    public string PrimaryColor { get; set; } = "#1A5C2E";
    public string SecondaryColor { get; set; } = "#C4A035";
    public string LogoUrl { get; set; } = "/assets/globex/logo.svg";
    public string FontFamily { get; set; } = "Inter, sans-serif";

    public Dictionary<string, string> ToCssVariables()
    {
        return new Dictionary<string, string>
        {
            ["--primary"] = PrimaryColor,
            ["--secondary"] = SecondaryColor,
            ["--font-family"] = FontFamily
        };
    }

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(PrimaryColor) && !string.IsNullOrWhiteSpace(LogoUrl);
    }
}
