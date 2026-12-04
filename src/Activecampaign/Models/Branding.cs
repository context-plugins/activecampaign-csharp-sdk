using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Branding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupid")]
    public string? Groupid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siteName")]
    public string? SiteName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siteLogo")]
    public string? SiteLogo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siteLogoSmall")]
    public string? SiteLogoSmall { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerTextValue")]
    public string? HeaderTextValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerHtmlValue")]
    public string? HeaderHtmlValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("footerTextValue")]
    public string? FooterTextValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("footerHtmlValue")]
    public string? FooterHtmlValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyright")]
    public string? Copyright { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("license")]
    public string? License { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public string? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("help")]
    public string? Help { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminTemplateHtm")]
    public string? AdminTemplateHtm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminTemplateCss")]
    public string? AdminTemplateCss { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicTemplateHtm")]
    public string? PublicTemplateHtm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicTemplateCss")]
    public string? PublicTemplateCss { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("favicon")]
    public JsonElement? Favicon { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Branding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Groupid.ValueEquals(other.Groupid)
            && SiteName.ValueEquals(other.SiteName)
            && SiteLogo.ValueEquals(other.SiteLogo)
            && SiteLogoSmall.ValueEquals(other.SiteLogoSmall)
            && HeaderTextValue.ValueEquals(other.HeaderTextValue)
            && HeaderHtmlValue.ValueEquals(other.HeaderHtmlValue)
            && FooterTextValue.ValueEquals(other.FooterTextValue)
            && FooterHtmlValue.ValueEquals(other.FooterHtmlValue)
            && Copyright.ValueEquals(other.Copyright)
            && Version.ValueEquals(other.Version)
            && License.ValueEquals(other.License)
            && Links.ValueEquals(other.Links)
            && Help.ValueEquals(other.Help)
            && AdminTemplateHtm.ValueEquals(other.AdminTemplateHtm)
            && AdminTemplateCss.ValueEquals(other.AdminTemplateCss)
            && PublicTemplateHtm.ValueEquals(other.PublicTemplateHtm)
            && PublicTemplateCss.ValueEquals(other.PublicTemplateCss)
            && Favicon.ValueEquals(other.Favicon)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Groupid);
        hash.AddValue(SiteName);
        hash.AddValue(SiteLogo);
        hash.AddValue(SiteLogoSmall);
        hash.AddValue(HeaderTextValue);
        hash.AddValue(HeaderHtmlValue);
        hash.AddValue(FooterTextValue);
        hash.AddValue(FooterHtmlValue);
        hash.AddValue(Copyright);
        hash.AddValue(Version);
        hash.AddValue(License);
        hash.AddValue(Links);
        hash.AddValue(Help);
        hash.AddValue(AdminTemplateHtm);
        hash.AddValue(AdminTemplateCss);
        hash.AddValue(PublicTemplateHtm);
        hash.AddValue(PublicTemplateCss);
        hash.AddValue(Favicon);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
