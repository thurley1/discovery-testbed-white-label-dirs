using Platform.Core;

namespace Globex.Customization;

public class GlobexContentRenderer
{
    public string TemplatePath { get; set; } = "templates/globex/default.html";
    public bool EnableMarkdown { get; set; } = false;
    public string BrandColor { get; set; } = "#1A5C2E";

    public string Render(ContentItem item)
    {
        var html = $"<div class='globex-content' style='color:{BrandColor}'>";
        html += $"<h1>{item.Title}</h1>";
        html += $"<div>{item.Body}</div>";
        html += "</div>";
        return html;
    }

    public string RenderPreview(ContentItem item)
    {
        return $"<span class='globex-preview'>{item.GetSummary(120)}</span>";
    }
}
