using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record CampaignsEditRequest
{
    /// <summary>
    /// Campaign name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Campaign type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Id of selected segment. Both integer segment id's and string based segment id's are supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentId")]
    public string? SegmentId { get; init; }

    /// <summary>
    /// Id of selected address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressId")]
    public int? AddressId { get; init; }

    /// <summary>
    /// Array of selected lists ids
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listIds")]
    public IReadOnlyList<int>? ListIds { get; init; }

    /// <summary>
    /// Turn on/off reply tracking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replyTrackingEnabled")]
    public bool? ReplyTrackingEnabled { get; init; }

    /// <summary>
    /// Turn on/off link tracking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkTrackingEnabled")]
    public bool? LinkTrackingEnabled { get; init; }

    /// <summary>
    /// Turn on/off google analytics link tracking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleAnalyticsLinkTrackingEnabled")]
    public bool? GoogleAnalyticsLinkTrackingEnabled { get; init; }

    /// <summary>
    /// Name of campaign in google analytics
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleAnalyticsCampaignName")]
    public string? GoogleAnalyticsCampaignName { get; init; }

    /// <summary>
    /// Turn on/off read tracking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readTrackingEnabled")]
    public bool? ReadTrackingEnabled { get; init; }

    /// <summary>
    /// Should send only to existing customers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendToExistingSubscribers")]
    public bool? SendToExistingSubscribers { get; init; }

    /// <summary>
    /// Campaign can contains split content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canSplitContent")]
    public bool? CanSplitContent { get; init; }

    /// <summary>
    /// Is campaign recurring
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring")]
    public bool? Recurring { get; init; }

    /// <summary>
    /// Determine value of responder offset in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responderDaysOffset")]
    public int? ResponderDaysOffset { get; init; }

    /// <summary>
    /// Determine value of responder offset in hours
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responderHoursOffset")]
    public int? ResponderHoursOffset { get; init; }

    /// <summary>
    /// Date of sending
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledDate")]
    public string? ScheduledDate { get; init; }

    /// <summary>
    /// Field basic on witch reminder will be triggered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminderField")]
    public string? ReminderField { get; init; }

    /// <summary>
    /// Value of reminder offset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminderOffset")]
    public int? ReminderOffset { get; init; }

    /// <summary>
    /// Type of reminder offset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminderOffsetType")]
    public string? ReminderOffsetType { get; init; }

    /// <summary>
    /// Format of reminder date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminderType")]
    public string? ReminderType { get; init; }

    /// <summary>
    /// Interval for RSS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rssInterval")]
    public int? RssInterval { get; init; }

    /// <summary>
    /// Type of split campaign
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("splitType")]
    public string? SplitType { get; init; }

    /// <summary>
    /// Period wait time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("splitWinnerWaitPeriod")]
    public int? SplitWinnerWaitPeriod { get; init; }

    /// <summary>
    /// Determine period type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("splitWinnerWaitPeriodType")]
    public string? SplitWinnerWaitPeriodType { get; init; }

    /// <summary>
    /// Is campaign public
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicCampaignArchive")]
    public bool? PublicCampaignArchive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CampaignsEditRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && SegmentId.ValueEquals(other.SegmentId)
            && AddressId.ValueEquals(other.AddressId)
            && ListIds.ValueEquals(other.ListIds)
            && ReplyTrackingEnabled.ValueEquals(other.ReplyTrackingEnabled)
            && LinkTrackingEnabled.ValueEquals(other.LinkTrackingEnabled)
            && GoogleAnalyticsLinkTrackingEnabled.ValueEquals(other.GoogleAnalyticsLinkTrackingEnabled)
            && GoogleAnalyticsCampaignName.ValueEquals(other.GoogleAnalyticsCampaignName)
            && ReadTrackingEnabled.ValueEquals(other.ReadTrackingEnabled)
            && SendToExistingSubscribers.ValueEquals(other.SendToExistingSubscribers)
            && CanSplitContent.ValueEquals(other.CanSplitContent)
            && Recurring.ValueEquals(other.Recurring)
            && ResponderDaysOffset.ValueEquals(other.ResponderDaysOffset)
            && ResponderHoursOffset.ValueEquals(other.ResponderHoursOffset)
            && ScheduledDate.ValueEquals(other.ScheduledDate)
            && ReminderField.ValueEquals(other.ReminderField)
            && ReminderOffset.ValueEquals(other.ReminderOffset)
            && ReminderOffsetType.ValueEquals(other.ReminderOffsetType)
            && ReminderType.ValueEquals(other.ReminderType)
            && RssInterval.ValueEquals(other.RssInterval)
            && SplitType.ValueEquals(other.SplitType)
            && SplitWinnerWaitPeriod.ValueEquals(other.SplitWinnerWaitPeriod)
            && SplitWinnerWaitPeriodType.ValueEquals(other.SplitWinnerWaitPeriodType)
            && PublicCampaignArchive.ValueEquals(other.PublicCampaignArchive)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(SegmentId);
        hash.AddValue(AddressId);
        hash.AddValue(ListIds);
        hash.AddValue(ReplyTrackingEnabled);
        hash.AddValue(LinkTrackingEnabled);
        hash.AddValue(GoogleAnalyticsLinkTrackingEnabled);
        hash.AddValue(GoogleAnalyticsCampaignName);
        hash.AddValue(ReadTrackingEnabled);
        hash.AddValue(SendToExistingSubscribers);
        hash.AddValue(CanSplitContent);
        hash.AddValue(Recurring);
        hash.AddValue(ResponderDaysOffset);
        hash.AddValue(ResponderHoursOffset);
        hash.AddValue(ScheduledDate);
        hash.AddValue(ReminderField);
        hash.AddValue(ReminderOffset);
        hash.AddValue(ReminderOffsetType);
        hash.AddValue(ReminderType);
        hash.AddValue(RssInterval);
        hash.AddValue(SplitType);
        hash.AddValue(SplitWinnerWaitPeriod);
        hash.AddValue(SplitWinnerWaitPeriodType);
        hash.AddValue(PublicCampaignArchive);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
