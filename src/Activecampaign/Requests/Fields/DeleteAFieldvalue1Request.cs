namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the DeleteAFieldvalue1 operation.
/// </summary>
public sealed record DeleteAFieldvalue1Request
{
    /// <summary>
    /// ID of the fieldValue to delete
    /// </summary>
    public required int Id { get; init; }
}
