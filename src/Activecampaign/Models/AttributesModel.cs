using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AttributesModel
{
    /// <summary>
    /// The domain name to add to the whitelist
    /// </summary>
    [JsonPropertyName("whitelisted_domain")]
    public string WhitelistedDomain { get; init; } = "example.com";

    /// <summary>
    /// The page to while list under the domain. <c>*</c> means all pages should be whitelisted. If only example.com/website needs to whitelisted, then the value should be <c>website</c>.
    /// </summary>
    [JsonPropertyName("whitelisted_page")]
    public string WhitelistedPage { get; init; } = "*";

    /// <summary>
    /// Whether to enable conversations
    /// </summary>
    [JsonPropertyName("conversations_enabled")]
    public bool ConversationsEnabled { get; init; } = false;

    /// <summary>
    /// Whether to enable web personalization
    /// </summary>
    [JsonPropertyName("wp_enabled")]
    public bool WpEnabled { get; init; } = false;

    /// <summary>
    /// Whether to enable site tracking
    /// </summary>
    [JsonPropertyName("tracking_enabled")]
    public bool TrackingEnabled { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
