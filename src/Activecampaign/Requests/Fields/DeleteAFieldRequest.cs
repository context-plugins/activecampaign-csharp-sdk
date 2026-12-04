namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the DeleteAField operation.
/// </summary>
public sealed record DeleteAFieldRequest
{
    /// <summary>
    /// ID of the field option to delete
    /// </summary>
    public required int Id { get; init; }
}
