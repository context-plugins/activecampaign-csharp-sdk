using Activecampaign.Models;

namespace Activecampaign.Requests.SavedResponses;

/// <summary>
/// The inputs of the UpdateASavedResponse operation.
/// </summary>
public sealed record UpdateASavedResponseRequest
{
    /// <summary>
    /// ID of the saved response to update
    /// </summary>
    public required int Id { get; init; }

    public SavedResponsesRequestUpdateASavedResponse? Body { get; init; }
}
