namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the DeleteAGroup1 operation.
/// </summary>
public sealed record DeleteAGroup1Request
{
    /// <summary>
    /// ID of the group to be deleted
    /// </summary>
    public required int Id { get; init; }
}
