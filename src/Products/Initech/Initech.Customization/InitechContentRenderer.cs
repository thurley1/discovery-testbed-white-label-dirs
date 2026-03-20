using Platform.Core;

namespace Initech.Customization;

public class InitechContentRenderer
{
    public string TemplatePath { get; set; } = "templates/initech/default.html";
    public bool EnableMarkdown { get; set; } = true;
    public string BrandColor { get; set; } = "#8B0000";

    public string Render(ContentItem item)
    {
        var html = $"<div class='initech-content' style='color:{BrandColor}'>";
        html += $"<h1>{item.Title}</h1>";
        html += $"<div>{item.Body}</div>";
        html += "</div>";
        return html;
    }

    public string RenderPreview(ContentItem item)
    {
        return $"<span class='initech-preview'>{item.GetSummary(80)}</span>";
    }
}
