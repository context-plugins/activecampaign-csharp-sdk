namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the DeleteAList operation.
/// </summary>
public sealed record DeleteAListRequest
{
    /// <summary>
    /// ID of the list to delete
    /// </summary>
    public required int Id { get; init; }
}
