using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record BrandingBrandingsRequest
{
    /// <summary>
    /// The group ID. This value will always be 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupid")]
    public int? Groupid { get; init; } = 3;

    /// <summary>
    /// Title of software. Example: 'ActiveCampaign Email Marketing'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siteName")]
    public string? SiteName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siteLogo")]
    public string? SiteLogo { get; init; }

    /// <summary>
    /// URL of small logo. Small logos appear in the header of the admin panel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siteLogoSmall")]
    public string? SiteLogoSmall { get; init; }

    /// <summary>
    /// Content of non-removable header. Example: text header content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerTextValue")]
    public string? HeaderTextValue { get; init; }

    /// <summary>
    /// Content of non-removable header. Example: &lt;p&gt;header content here&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerHtmlValue")]
    public string? HeaderHtmlValue { get; init; }

    /// <summary>
    /// Content of non-removeable footer. Example: text footer content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("footerTextValue")]
    public string? FooterTextValue { get; init; }

    /// <summary>
    /// Content of non-removeable footer. Example: &lt;p&gt;footer content here&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("footerHtmlValue")]
    public string? FooterHtmlValue { get; init; }

    /// <summary>
    /// unknown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyright")]
    public bool? Copyright { get; init; }

    /// <summary>
    /// unknown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public bool? Version { get; init; }

    /// <summary>
    /// unknown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("license")]
    public bool? License { get; init; }

    /// <summary>
    /// External links. To enable (which is the default) exclude this parameter entirely. To disable (remove our branding), just pass this parameter with any value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public bool? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("help")]
    public string? Help { get; init; }

    /// <summary>
    /// The actual HTML template (ONLY AVAILABLE FOR CERTAIN PLANS)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminTemplateHtm")]
    public string? AdminTemplateHtm { get; init; }

    /// <summary>
    /// The actual CSS. Example: test color: green; (ONLY AVAILABLE FOR CERTAIN PLANS)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminTemplateCss")]
    public string? AdminTemplateCss { get; init; }

    /// <summary>
    /// The actual HTML template (ONLY AVAILABLE FOR CERTAIN PLANS)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicTemplateHtm")]
    public string? PublicTemplateHtm { get; init; }

    /// <summary>
    /// The actual CSS. Example: test color: green; (ONLY AVAILABLE FOR CERTAIN PLANS)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicTemplateCss")]
    public string? PublicTemplateCss { get; init; }

    /// <summary>
    /// URL of the favicon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("favicon")]
    public string? Favicon { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
