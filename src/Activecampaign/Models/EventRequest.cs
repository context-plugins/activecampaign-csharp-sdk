using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record EventRequest
{
    /// <summary>
    /// This value is unique to your ActiveCampaign account and can be found named "Event Key" on "Website" -&gt; "Site Tracking" (scroll down to Event tracking) inside your ActiveCampaign account.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the event you wish to track. (Max of 32 Characters)
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A value you wish to store for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventdata")]
    public string? Eventdata { get; init; }

    /// <summary>
    /// This value is unique to your ActiveCampaign account and can be found named "actid" on "Website" -&gt; "Site Tracking" (scroll down to Event tracking) API.
    /// </summary>
    [JsonPropertyName("actid")]
    public required string Actid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The json-encoded email address of the contact you wish to track this event for. {"email":"visitor@example.com"})
    /// </summary>
    [JsonPropertyName("visit")]
    public required string Visit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
