using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;

namespace Activecampaign.Models;

public record PipelinesListResponse
{
    [JsonPropertyName("range")]
    public required RangeInfo Range
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pipelines")]
    public required IReadOnlyList<PipelineSummary> Pipelines
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pagination")]
    public required PaginationModel Pagination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(PipelinesListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Range.ValueEquals(other.Range)
            && Currency.ValueEquals(other.Currency)
            && Pipelines.ValueEquals(other.Pipelines)
            && Pagination.ValueEquals(other.Pagination);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Range);
        hash.AddValue(Currency);
        hash.AddValue(Pipelines);
        hash.AddValue(Pagination);

        return hash.ToHashCode();
    }
}
