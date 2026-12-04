using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record BroadcastUpdateRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address_id")]
    public int? AddressId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_urls")]
    public IReadOnlyList<string>? MediaUrls { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preview_url")]
    [Format(FormatKind.Uri)]
    public string? PreviewUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shorten_track_links_enabled")]
    public bool? ShortenTrackLinksEnabled { get; init; }

    /// <summary>
    /// Status of the broadcast. pending_review starts kicks off the broadcast to be sent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusActiveCampaignSmsBroadcastBroadcastsApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_date")]
    public DateTimeOffset? ScheduledDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sent_to_count")]
    public int? SentToCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list_ids")]
    public IReadOnlyList<int>? ListIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segment_id")]
    public string? SegmentId { get; init; }

    /// <summary>
    /// custom run id generated from segmentMatchSome endpoint and passing a valid segment id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_run_id")]
    public Guid? CustomRunId { get; init; }

    /// <summary>
    /// custom segment id generated from segmentsV2 endpoint and passing in a valid audience
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_segment_id")]
    public Guid? CustomSegmentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label_ids")]
    public IReadOnlyList<int>? LabelIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BroadcastUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && AddressId.ValueEquals(other.AddressId)
            && Body.ValueEquals(other.Body)
            && MediaUrls.ValueEquals(other.MediaUrls)
            && PreviewUrl.ValueEquals(other.PreviewUrl)
            && ShortenTrackLinksEnabled.ValueEquals(other.ShortenTrackLinksEnabled)
            && Status.ValueEquals(other.Status)
            && ScheduledDate.ValueEquals(other.ScheduledDate)
            && SentToCount.ValueEquals(other.SentToCount)
            && ListIds.ValueEquals(other.ListIds)
            && SegmentId.ValueEquals(other.SegmentId)
            && CustomRunId.ValueEquals(other.CustomRunId)
            && CustomSegmentId.ValueEquals(other.CustomSegmentId)
            && LabelIds.ValueEquals(other.LabelIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(AddressId);
        hash.AddValue(Body);
        hash.AddValue(MediaUrls);
        hash.AddValue(PreviewUrl);
        hash.AddValue(ShortenTrackLinksEnabled);
        hash.AddValue(Status);
        hash.AddValue(ScheduledDate);
        hash.AddValue(SentToCount);
        hash.AddValue(ListIds);
        hash.AddValue(SegmentId);
        hash.AddValue(CustomRunId);
        hash.AddValue(CustomSegmentId);
        hash.AddValue(LabelIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
