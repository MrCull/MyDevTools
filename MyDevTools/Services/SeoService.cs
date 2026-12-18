using System.Text.Json;

namespace MyDevTools.Services;

/// <summary>
/// Site-wide SEO constants and schema.org JSON-LD builders. Canonical URLs always use the
/// production host so preview deployments and mixed-case URLs consolidate onto one page.
/// </summary>
public static class SeoService
{
    public const string SiteUrl = "https://blazor.mydevtools.org";
    public const string SiteName = "My Dev Tools";
    public const string PrivacyBlurb = "Free and private: runs entirely in your browser, nothing is sent to a server.";

    public static string AbsoluteUrl(string path) => path is "" or "/" ? $"{SiteUrl}/" : $"{SiteUrl}/{path.TrimStart('/')}";

    public static string WebsiteJsonLd(string description) => Serialize(new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "WebSite",
        ["@id"] = $"{SiteUrl}/#website",
        ["name"] = SiteName,
        ["url"] = AbsoluteUrl("/"),
        ["description"] = description,
        ["inLanguage"] = "en",
    });

    public static string ToolJsonLd(string name, string path, string description) => Serialize(new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@graph"] = new object[]
        {
            new Dictionary<string, object>
            {
                ["@type"] = "WebApplication",
                ["name"] = name,
                ["url"] = AbsoluteUrl(path),
                ["description"] = description,
                ["applicationCategory"] = "DeveloperApplication",
                ["operatingSystem"] = "Any",
                ["browserRequirements"] = "Requires JavaScript and WebAssembly",
                ["isAccessibleForFree"] = true,
                ["offers"] = new Dictionary<string, object> { ["@type"] = "Offer", ["price"] = "0", ["priceCurrency"] = "USD" },
                ["isPartOf"] = new Dictionary<string, object> { ["@id"] = $"{SiteUrl}/#website" },
            },
            new Dictionary<string, object>
            {
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new object[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = SiteName, ["item"] = AbsoluteUrl("/") },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = name, ["item"] = AbsoluteUrl(path) },
                },
            },
        },
    });

    // Escape '<' so the JSON can never close the surrounding <script> element.
    private static string Serialize(object value) => JsonSerializer.Serialize(value).Replace("<", "\\u003c");
}
