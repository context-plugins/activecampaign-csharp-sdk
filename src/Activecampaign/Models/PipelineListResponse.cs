using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Models;

public record PipelineListResponse
{
    [JsonPropertyName("pipelines")]
    public required Pipelines Pipelines
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pagination")]
    public required PipelineListPagination Pagination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
