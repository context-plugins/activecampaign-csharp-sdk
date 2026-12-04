using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.CrmSync;

/// <summary>
/// The inputs of the GetCrmSyncListPipelines operation.
/// </summary>
public sealed record GetCrmSyncListPipelinesRequest
{
    public string? Search { get; init; }

    [Minimum(1)]
    public int Page { get; init; } = 1;

    [Minimum(1)]
    [Maximum(1000)]
    public int Limit { get; init; } = 10;

    public SortByPartnersCrmSyncApi SortBy { get; init; } = SortByPartnersCrmSyncApi.PipelineName;

    public SortDirection SortDirection { get; init; } = SortDirection.Asc;
}
