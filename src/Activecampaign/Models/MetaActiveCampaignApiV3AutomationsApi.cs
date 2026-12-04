using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record MetaActiveCampaignApiV3AutomationsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public string? Total { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("starts")]
    public IReadOnlyList<Start>? Starts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filtered")]
    public bool? Filtered { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("smsLogs")]
    public IReadOnlyList<JsonElement>? SmsLogs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetaActiveCampaignApiV3AutomationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Total.ValueEquals(other.Total)
            && Starts.ValueEquals(other.Starts)
            && Filtered.ValueEquals(other.Filtered)
            && SmsLogs.ValueEquals(other.SmsLogs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Total);
        hash.AddValue(Starts);
        hash.AddValue(Filtered);
        hash.AddValue(SmsLogs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
