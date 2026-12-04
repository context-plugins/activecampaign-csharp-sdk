using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.CrmSync;

/// <summary>
/// The inputs of the GetCrmSyncGetPipelineSyncConfig operation.
/// </summary>
public sealed record GetCrmSyncGetPipelineSyncConfigRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int PipelineId { get; init; }
}
