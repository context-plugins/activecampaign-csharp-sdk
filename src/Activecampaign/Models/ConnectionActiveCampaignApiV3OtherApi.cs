using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ConnectionActiveCampaignApiV3OtherApi
{
    /// <summary>
    /// The name of the service.
    /// </summary>
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The id of the account in the external service.
    /// </summary>
    [JsonPropertyName("externalid")]
    public required string Externalid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name associated with the account in the external service. Often this will be a company name (e.g., 'My Toystore, Inc.').
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL to a logo image for the external service.
    /// </summary>
    [JsonPropertyName("logoUrl")]
    public required string LogoUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL to a page where the integration with the external service can be managed in the third-party's website.
    /// </summary>
    [JsonPropertyName("linkUrl")]
    public required string LinkUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of list where new contacts from connection will be synced
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listId")]
    public string? ListId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
