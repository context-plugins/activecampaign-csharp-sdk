using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record BroadcastMessage
{
    /// <summary>
    /// Unique identifier for the broadcast
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>
    /// Name of the broadcast
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// ID used to get sender name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address_id")]
    public int? AddressId { get; init; }

    /// <summary>
    /// SMS message content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    /// <summary>
    /// Media URLs for MMS messages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_urls")]
    public IReadOnlyList<string>? MediaUrls { get; init; }

    /// <summary>
    /// URL for message preview
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preview_url")]
    [Format(FormatKind.Uri)]
    public string? PreviewUrl { get; init; }

    /// <summary>
    /// Whether link shortening is enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shorten_track_links_enabled")]
    public bool? ShortenTrackLinksEnabled { get; init; }

    /// <summary>
    /// Current status of the broadcast
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusBroadcastMessage? Status { get; init; }

    /// <summary>
    /// Date when broadcast was sent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sent_date")]
    public DateTimeOffset? SentDate { get; init; }

    /// <summary>
    /// Scheduled send date (UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_date")]
    public DateTimeOffset? ScheduledDate { get; init; }

    /// <summary>
    /// custom run id generated from segmentMatchSome endpoint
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

    /// <summary>
    /// User ID who scheduled the broadcast
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_by")]
    public int? ScheduledBy { get; init; }

    /// <summary>
    /// Number of recipients
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sent_to_count")]
    public int? SentToCount { get; init; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// User ID who created the broadcast
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_by")]
    public int? CreatedBy { get; init; }

    /// <summary>
    /// Last update timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// User ID who last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_by")]
    public int? UpdatedBy { get; init; }

    /// <summary>
    /// Deletion timestamp (for soft deletes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted_at")]
    public DateTimeOffset? DeletedAt { get; init; }

    /// <summary>
    /// Sift approval status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sift_approved")]
    public int? SiftApproved { get; init; }

    /// <summary>
    /// ARC approval status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arc_approved")]
    public int? ArcApproved { get; init; }

    /// <summary>
    /// Whether quiet hours are enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quiet_hours_enabled")]
    public int? QuietHoursEnabled { get; init; }

    /// <summary>
    /// Associated list IDs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list_ids")]
    public IReadOnlyList<int>? ListIds { get; init; }

    /// <summary>
    /// Segment ID (can be UUID or integer string)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segment_id")]
    public string? SegmentId { get; init; }

    /// <summary>
    /// Associated label IDs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label_ids")]
    public IReadOnlyList<int>? LabelIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BroadcastMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && AddressId.ValueEquals(other.AddressId)
            && Body.ValueEquals(other.Body)
            && MediaUrls.ValueEquals(other.MediaUrls)
            && PreviewUrl.ValueEquals(other.PreviewUrl)
            && ShortenTrackLinksEnabled.ValueEquals(other.ShortenTrackLinksEnabled)
            && Status.ValueEquals(other.Status)
            && SentDate.ValueEquals(other.SentDate)
            && ScheduledDate.ValueEquals(other.ScheduledDate)
            && CustomRunId.ValueEquals(other.CustomRunId)
            && CustomSegmentId.ValueEquals(other.CustomSegmentId)
            && ScheduledBy.ValueEquals(other.ScheduledBy)
            && SentToCount.ValueEquals(other.SentToCount)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && DeletedAt.ValueEquals(other.DeletedAt)
            && SiftApproved.ValueEquals(other.SiftApproved)
            && ArcApproved.ValueEquals(other.ArcApproved)
            && QuietHoursEnabled.ValueEquals(other.QuietHoursEnabled)
            && ListIds.ValueEquals(other.ListIds)
            && SegmentId.ValueEquals(other.SegmentId)
            && LabelIds.ValueEquals(other.LabelIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(AddressId);
        hash.AddValue(Body);
        hash.AddValue(MediaUrls);
        hash.AddValue(PreviewUrl);
        hash.AddValue(ShortenTrackLinksEnabled);
        hash.AddValue(Status);
        hash.AddValue(SentDate);
        hash.AddValue(ScheduledDate);
        hash.AddValue(CustomRunId);
        hash.AddValue(CustomSegmentId);
        hash.AddValue(ScheduledBy);
        hash.AddValue(SentToCount);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(DeletedAt);
        hash.AddValue(SiftApproved);
        hash.AddValue(ArcApproved);
        hash.AddValue(QuietHoursEnabled);
        hash.AddValue(ListIds);
        hash.AddValue(SegmentId);
        hash.AddValue(LabelIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
