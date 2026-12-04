using Activecampaign.Models;

namespace Activecampaign.Requests.SavedResponses;

/// <summary>
/// The inputs of the SavedResponsesInvoke operation.
/// </summary>
public sealed record SavedResponsesOperationRequest
{
    public SavedResponsesRequest? Body { get; init; }
}
