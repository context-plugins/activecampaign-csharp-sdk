using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;

namespace Activecampaign.Models;

public record AssignAccountsToProfileRequest
{
    [JsonPropertyName("account_ids")]
    [MinLength(1)]
    public required IReadOnlyList<int> AccountIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reassign")]
    public bool? Reassign { get; init; }

    public virtual bool Equals(AssignAccountsToProfileRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIds.ValueEquals(other.AccountIds)
            && Reassign.ValueEquals(other.Reassign);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIds);
        hash.AddValue(Reassign);

        return hash.ToHashCode();
    }
}
