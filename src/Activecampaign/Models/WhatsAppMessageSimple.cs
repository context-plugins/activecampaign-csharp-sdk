using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record WhatsAppMessageSimple
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("to_number")]
    public required string ToNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("from_number")]
    public required string FromNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    [JsonPropertyName("direction")]
    public required string Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    [JsonPropertyName("contact")]
    public required string Contact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required MessageStatusEnum Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("queued_on")]
    public required DateTimeOffset? QueuedOn { get; init; }

    [JsonPropertyName("accepted_on")]
    public required DateTimeOffset? AcceptedOn { get; init; }

    [JsonPropertyName("sent_on")]
    public required DateTimeOffset? SentOn { get; init; }

    [JsonPropertyName("delivered_on")]
    public required DateTimeOffset? DeliveredOn { get; init; }

    [JsonPropertyName("read_on")]
    public required DateTimeOffset? ReadOn { get; init; }

    [JsonPropertyName("failed_on")]
    public required DateTimeOffset? FailedOn { get; init; }

    [JsonPropertyName("provider_id")]
    public required string? ProviderId { get; init; }

    [JsonPropertyName("provider_error_code")]
    public required string? ProviderErrorCode { get; init; }

    [JsonPropertyName("provider_error_message")]
    public required string? ProviderErrorMessage { get; init; }

    [JsonPropertyName("sent_by")]
    public required SimpleUser SentBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("is_deleted")]
    public required bool IsDeleted { get; init; }

    [JsonPropertyName("content")]
    public required JsonElement Content { get; init; }

    [JsonPropertyName("whatsapp_template")]
    public required Guid? WhatsappTemplate { get; init; }

    [JsonPropertyName("content_type")]
    public required string? ContentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_url")]
    [MaxLength(2000)]
    [Format(FormatKind.Uri)]
    public string? ContentUrl { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>audio</c> - Audio</description></item>
    ///   <item><description><c>voice</c> - Voice</description></item>
    ///   <item><description><c>button</c> - Button</description></item>
    ///   <item><description><c>document</c> - Document</description></item>
    ///   <item><description><c>text</c> - Text</description></item>
    ///   <item><description><c>image</c> - Image</description></item>
    ///   <item><description><c>interactive</c> - Interactive</description></item>
    ///   <item><description><c>order</c> - Order</description></item>
    ///   <item><description><c>sticker</c> - Sticker</description></item>
    ///   <item><description><c>system</c> - System</description></item>
    ///   <item><description><c>unknown</c> - Unknown</description></item>
    ///   <item><description><c>video</c> - Video</description></item>
    ///   <item><description><c>unsupported</c> - Unsupported</description></item>
    ///   <item><description><c>location</c> - Location</description></item>
    ///   <item><description><c>contacts</c> - Contacts</description></item>
    ///   <item><description><c>template</c> - Template</description></item>
    ///   <item><description><c>reaction</c> - Reaction</description></item>
    ///   <item><description><c>ephemeral</c> - Ephemeral</description></item>
    ///   <item><description><c>request_welcome</c> - Request Welcome</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("msg_type")]
    public MessageTypeEnum? MsgType { get; init; }

    [JsonPropertyName("failed_attempts")]
    public required int FailedAttempts { get; init; }

    [JsonPropertyName("source")]
    public required MessageSourceEnum Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WhatsAppMessageSimple? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ToNumber.ValueEquals(other.ToNumber)
            && FromNumber.ValueEquals(other.FromNumber)
            && Body.ValueEquals(other.Body)
            && Direction.ValueEquals(other.Direction)
            && Timestamp.ValueEquals(other.Timestamp)
            && Contact.ValueEquals(other.Contact)
            && Status.ValueEquals(other.Status)
            && QueuedOn.ValueEquals(other.QueuedOn)
            && AcceptedOn.ValueEquals(other.AcceptedOn)
            && SentOn.ValueEquals(other.SentOn)
            && DeliveredOn.ValueEquals(other.DeliveredOn)
            && ReadOn.ValueEquals(other.ReadOn)
            && FailedOn.ValueEquals(other.FailedOn)
            && ProviderId.ValueEquals(other.ProviderId)
            && ProviderErrorCode.ValueEquals(other.ProviderErrorCode)
            && ProviderErrorMessage.ValueEquals(other.ProviderErrorMessage)
            && SentBy.ValueEquals(other.SentBy)
            && IsDeleted.ValueEquals(other.IsDeleted)
            && Content.ValueEquals(other.Content)
            && WhatsappTemplate.ValueEquals(other.WhatsappTemplate)
            && ContentType.ValueEquals(other.ContentType)
            && ContentUrl.ValueEquals(other.ContentUrl)
            && MsgType.ValueEquals(other.MsgType)
            && FailedAttempts.ValueEquals(other.FailedAttempts)
            && Source.ValueEquals(other.Source)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ToNumber);
        hash.AddValue(FromNumber);
        hash.AddValue(Body);
        hash.AddValue(Direction);
        hash.AddValue(Timestamp);
        hash.AddValue(Contact);
        hash.AddValue(Status);
        hash.AddValue(QueuedOn);
        hash.AddValue(AcceptedOn);
        hash.AddValue(SentOn);
        hash.AddValue(DeliveredOn);
        hash.AddValue(ReadOn);
        hash.AddValue(FailedOn);
        hash.AddValue(ProviderId);
        hash.AddValue(ProviderErrorCode);
        hash.AddValue(ProviderErrorMessage);
        hash.AddValue(SentBy);
        hash.AddValue(IsDeleted);
        hash.AddValue(Content);
        hash.AddValue(WhatsappTemplate);
        hash.AddValue(ContentType);
        hash.AddValue(ContentUrl);
        hash.AddValue(MsgType);
        hash.AddValue(FailedAttempts);
        hash.AddValue(Source);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
