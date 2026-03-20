namespace Acme.Customization;

public class AcmeThemeConfig
{
    public string PrimaryColor { get; set; } = "#003366";
    public string SecondaryColor { get; set; } = "#FF6600";
    public string LogoUrl { get; set; } = "/assets/acme/logo.svg";
    public string FontFamily { get; set; } = "Roboto, sans-serif";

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
