using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record SimpleChannel
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>WHATSAPP</c> - Whatsapp</description></item>
    ///   <item><description><c>EMAIL</c> - Email</description></item>
    ///   <item><description><c>INSTAGRAM</c> - Instagram</description></item>
    ///   <item><description><c>FB_MESSENGER</c> - Fb Messenger</description></item>
    ///   <item><description><c>TELEGRAM</c> - Telegram</description></item>
    ///   <item><description><c>SMS</c> - Sms</description></item>
    ///   <item><description><c>VOICE</c> - Voice</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channel_type")]
    public ChannelTypeEnum? ChannelType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [MaxLength(100)]
    public string? Name { get; init; }

    [JsonPropertyName("channel_id")]
    [MaxLength(100)]
    public required string ChannelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>NEW</c> - New</description></item>
    ///   <item><description><c>ACTIVE</c> - Active</description></item>
    ///   <item><description><c>INACTIVE</c> - Inactive</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public ChannelStatusEnum? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>META_CLOUD_API</c> - Meta Cloud Api</description></item>
    ///   <item><description><c>TECH_PROVIDER_CLOUD_API</c> - Tech Provider Cloud Api</description></item>
    ///   <item><description><c>D360_CLOUD_API</c> - D360 Cloud Api</description></item>
    ///   <item><description><c>360DIALOG</c> - Dialog360</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channel_provider")]
    public ChannelProviderEnum? ChannelProvider { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_sandbox")]
    public bool? IsSandbox { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
