using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record StripoConfigResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stripoScriptSrc")]
    public string? StripoScriptSrc { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stripoApiBaseUrl")]
    public string? StripoApiBaseUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localeCode")]
    public string? LocaleCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedScriptSourceDomains")]
    public IReadOnlyList<string>? AllowedScriptSourceDomains { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentApiUrl")]
    public string? ContentApiUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostedMounterJsUrl")]
    public string? HostedMounterJsUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("colorPickerBrandKits")]
    public IReadOnlyList<ColorPickerBrandKit>? ColorPickerBrandKits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brandingFooterHtmlContent")]
    public string? BrandingFooterHtmlContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allMessagesArr")]
    public IReadOnlyList<AllMessagesArr>? AllMessagesArr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StripoConfigResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StripoScriptSrc.ValueEquals(other.StripoScriptSrc)
            && StripoApiBaseUrl.ValueEquals(other.StripoApiBaseUrl)
            && LocaleCode.ValueEquals(other.LocaleCode)
            && AllowedScriptSourceDomains.ValueEquals(other.AllowedScriptSourceDomains)
            && ContentApiUrl.ValueEquals(other.ContentApiUrl)
            && HostedMounterJsUrl.ValueEquals(other.HostedMounterJsUrl)
            && ColorPickerBrandKits.ValueEquals(other.ColorPickerBrandKits)
            && BrandingFooterHtmlContent.ValueEquals(other.BrandingFooterHtmlContent)
            && AllMessagesArr.ValueEquals(other.AllMessagesArr)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StripoScriptSrc);
        hash.AddValue(StripoApiBaseUrl);
        hash.AddValue(LocaleCode);
        hash.AddValue(AllowedScriptSourceDomains);
        hash.AddValue(ContentApiUrl);
        hash.AddValue(HostedMounterJsUrl);
        hash.AddValue(ColorPickerBrandKits);
        hash.AddValue(BrandingFooterHtmlContent);
        hash.AddValue(AllMessagesArr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
