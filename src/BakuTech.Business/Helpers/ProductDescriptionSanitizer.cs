
using Ganss.Xss;

namespace BakuTech.Business.Helpers;

public static class ProductDescriptionSanitizer
{
    private static readonly HtmlSanitizer Sanitizer = CreateSanitizer();

    private static HtmlSanitizer CreateSanitizer()
    {
        var sanitizer = new HtmlSanitizer();

        sanitizer.AllowedTags.Clear();

        sanitizer.AllowedTags.UnionWith(new[]
        {
            "p", "br",
            "strong", "b",
            "em", "i",
            "u", "s",
            "a",
            "h1", "h2", "h3", "h4", "h5", "h6",
            "ul", "ol", "li",
            "blockquote",
            "span",
            "div"
        });

        sanitizer.AllowedAttributes.Clear();

        sanitizer.AllowedAttributes.UnionWith(new[]
{
    "style",
    "href",
    "target",
    "rel"
});

        sanitizer.AllowedCssProperties.Clear();

        sanitizer.AllowedCssProperties.UnionWith(new[]
        {
            "font-size",
            "font-weight",
            "font-style",
            "text-decoration",
            "text-align",
            "color",
            "background-color"
        });

        sanitizer.AllowedSchemes.Clear();

        return sanitizer;
    }

    public static string? Sanitize(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return html;

        return Sanitizer.Sanitize(html);
    }
}
