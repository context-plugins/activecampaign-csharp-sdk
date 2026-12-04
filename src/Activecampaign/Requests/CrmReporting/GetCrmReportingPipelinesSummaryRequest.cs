using System;

namespace Activecampaign.Requests.CrmReporting;

/// <summary>
/// The inputs of the GetCrmReportingPipelinesSummary operation.
/// </summary>
public sealed record GetCrmReportingPipelinesSummaryRequest
{
    public required DateTimeOffset StartDate { get; init; }

    public required DateTimeOffset EndDate { get; init; }

    public string Timezone { get; init; } = "UTC";

    public string? Search { get; init; }
}
