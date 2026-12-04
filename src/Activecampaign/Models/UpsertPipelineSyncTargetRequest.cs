using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record UpsertPipelineSyncTargetRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypePartnersCrmSyncApi? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_ids")]
    public IReadOnlyList<int>? AccountIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label_ids")]
    public IReadOnlyList<int>? LabelIds { get; init; }

    public virtual bool Equals(UpsertPipelineSyncTargetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && AccountIds.ValueEquals(other.AccountIds)
            && LabelIds.ValueEquals(other.LabelIds);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(AccountIds);
        hash.AddValue(LabelIds);

        return hash.ToHashCode();
    }
}
