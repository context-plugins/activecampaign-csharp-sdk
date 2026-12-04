using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactDealContactDealsRequest
{
    /// <summary>
    /// Deal's id
    /// </summary>
    [JsonPropertyName("deal")]
    public required string Deal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contact's id
    /// </summary>
    [JsonPropertyName("contact")]
    public required string Contact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
