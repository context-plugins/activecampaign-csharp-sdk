using System;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.CrmReporting;

/// <summary>
/// The inputs of the GetCrmReportingListPipelines operation.
/// </summary>
public sealed record GetCrmReportingListPipelinesRequest
{
    public required DateTimeOffset StartDate { get; init; }

    public required DateTimeOffset EndDate { get; init; }

    public string Timezone { get; init; } = "UTC";

    public string? Search { get; init; }

    [Minimum(1)]
    public int Page { get; init; } = 1;

    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 10;
}
