using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models;

namespace Activecampaign.Requests.CrmSync;

/// <summary>
/// The inputs of the PutCrmSyncPutPipelineSyncConfig operation.
/// </summary>
public sealed record PutCrmSyncPutPipelineSyncConfigRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int PipelineId { get; init; }

    public required UpsertPipelineSyncRequest Body { get; init; }
}
