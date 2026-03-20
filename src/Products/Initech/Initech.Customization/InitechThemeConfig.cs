namespace Initech.Customization;

public class InitechThemeConfig
{
    public string PrimaryColor { get; set; } = "#8B0000";
    public string SecondaryColor { get; set; } = "#4A4A4A";
    public string LogoUrl { get; set; } = "/assets/initech/logo.svg";
    public string FontFamily { get; set; } = "Arial, sans-serif";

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
