using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record RelationshipsRecordCustomObjectsRecordsRequest
{
    /// <summary>
    /// List of Contact integers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary-contact")]
    public IReadOnlyList<int>? PrimaryContact { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RelationshipsRecordCustomObjectsRecordsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryContact.ValueEquals(other.PrimaryContact)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryContact);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
