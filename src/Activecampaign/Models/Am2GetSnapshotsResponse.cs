using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;

namespace Activecampaign.Models;

public record Am2GetSnapshotsResponse
{
    /// <summary>
    /// List of account snapshots for the reseller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshots")]
    public IReadOnlyList<Am2SnapshotResponse>? Snapshots { get; init; }

    /// <summary>
    /// Next cursor token. Use it as query parameter as ?next_cursor=&lt;cursor&gt;.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string NextCursor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(Am2GetSnapshotsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Snapshots.ValueEquals(other.Snapshots)
            && NextCursor.ValueEquals(other.NextCursor);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Snapshots);
        hash.AddValue(NextCursor);

        return hash.ToHashCode();
    }
}
