using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Data
{
    [JsonPropertyName("attributes")]
    public required AttributesModel Attributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public string Type { get; init; } = "urlWhitelistings";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
