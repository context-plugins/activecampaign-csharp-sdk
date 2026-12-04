using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record PipelineSyncTargetResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypePartnersCrmSyncApi? Type { get; init; }

    [JsonPropertyName("account_ids")]
    public required IReadOnlyList<int> AccountIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("label_ids")]
    public required IReadOnlyList<int> LabelIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(PipelineSyncTargetResponse? other)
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
