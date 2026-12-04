using Activecampaign.Models;

namespace Activecampaign.Requests.CrmSyncSettings;

/// <summary>
/// The inputs of the PutCrmSyncSettingsUpdate operation.
/// </summary>
public sealed record PutCrmSyncSettingsUpdateRequest
{
    public required UpdateSettingsRequest Body { get; init; }
}
