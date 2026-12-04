using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;

namespace Activecampaign.Models;

public record ListAccountForSnapshotResponse
{
    /// <summary>
    /// List of accounts available for snapshots.
    /// </summary>
    [JsonPropertyName("accounts")]
    public required IReadOnlyList<AccountForSnapshotResponse> Accounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(ListAccountForSnapshotResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Accounts.ValueEquals(other.Accounts);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Accounts);

        return hash.ToHashCode();
    }
}
