using Activecampaign.Models;

namespace Activecampaign.Requests.Recipients;

/// <summary>
/// The inputs of the ExportBroadcastRecipients operation.
/// </summary>
public sealed record ExportBroadcastRecipientsRequest
{
    /// <summary>
    /// Broadcast ID
    /// </summary>
    public required int BroadcastId { get; init; }

    public required SmsBroadcastsRecipientsExportRequest Body { get; init; }
}
