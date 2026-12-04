namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteTask operation.
/// </summary>
public sealed record DeleteTaskRequest
{
    /// <summary>
    /// The task id
    /// </summary>
    public required int Id { get; init; }
}
