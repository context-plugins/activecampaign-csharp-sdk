using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record LocationMessage
{
    [JsonPropertyName("address")]
    [MaxLength(500)]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("place_name")]
    [MaxLength(500)]
    public string? PlaceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("place_url")]
    [MaxLength(200)]
    [Format(FormatKind.Uri)]
    public string? PlaceUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("map_screenshot_url")]
    [MaxLength(200)]
    [Format(FormatKind.Uri)]
    public string? MapScreenshotUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
