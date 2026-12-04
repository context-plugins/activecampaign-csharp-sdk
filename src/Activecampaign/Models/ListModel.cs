using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ListModel
{
    /// <summary>
    /// Name of the list to create
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL-safe list name. Example: 'list-name-sample'
    /// </summary>
    [JsonPropertyName("stringid")]
    public required string Stringid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The website URL this list is for.
    /// </summary>
    [JsonPropertyName("sender_url")]
    public required string SenderUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A reminder for your contacts as to why they are on this list and you are messaging them.
    /// </summary>
    [JsonPropertyName("sender_reminder")]
    public required string SenderReminder
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Boolean value indicating whether or not to send the last sent campaign to this list to a new subscriber upon subscribing. 1 = yes, 0 = no
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("send_last_broadcast")]
    public bool? SendLastBroadcast { get; init; } = false;

    /// <summary>
    /// Comma-separated list of email addresses to send a copy of all mailings to upon send
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("carboncopy")]
    public string? Carboncopy { get; init; }

    /// <summary>
    /// Comma-separated list of email addresses to notify when a new subscriber joins this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscription_notify")]
    public string? SubscriptionNotify { get; init; }

    /// <summary>
    /// Comma-separated list of email addresses to notify when a subscriber unsubscribes from this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscription_notify")]
    public string? UnsubscriptionNotify { get; init; }

    /// <summary>
    /// User Id of the list owner.  A list owner is able to control campaign branding.  A property of list.userid also exists on this object; both properties map to the same list owner field and are being maintained in the response object for backward compatibility.  If you post values for both list.user and list.userid, the value of list.user will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public int? User { get; init; }

    /// <summary>
    /// Type of channel for the list. Possible values are <c>email</c> or <c>sms</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channel")]
    public string? Channel { get; init; } = "email";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
