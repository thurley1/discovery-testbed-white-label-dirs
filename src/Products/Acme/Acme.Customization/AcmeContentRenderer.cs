using Platform.Core;

namespace Acme.Customization;

public class AcmeContentRenderer
{
    public string TemplatePath { get; set; } = "templates/acme/default.html";
    public bool EnableMarkdown { get; set; } = true;
    public string BrandColor { get; set; } = "#003366";

    public string Render(ContentItem item)
    {
        var html = $"<div class='acme-content' style='color:{BrandColor}'>";
        html += $"<h1>{item.Title}</h1>";
        html += $"<div>{item.Body}</div>";
        html += "</div>";
        return html;
    }

    public string RenderPreview(ContentItem item)
    {
        return $"<span class='acme-preview'>{item.GetSummary(100)}</span>";
    }
}
