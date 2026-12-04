using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record SmsBroadcastsRecipientsExportRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_date")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end_date")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engagement")]
    public IReadOnlyList<string>? Engagement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliverability")]
    public IReadOnlyList<string>? Deliverability { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("search")]
    public string? Search { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order")]
    public IReadOnlyDictionary<string, JsonElement>? Order
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SmsBroadcastsRecipientsExportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && Engagement.ValueEquals(other.Engagement)
            && Deliverability.ValueEquals(other.Deliverability)
            && Search.ValueEquals(other.Search)
            && Order.ValueEquals(other.Order)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(Engagement);
        hash.AddValue(Deliverability);
        hash.AddValue(Search);
        hash.AddValue(Order);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
