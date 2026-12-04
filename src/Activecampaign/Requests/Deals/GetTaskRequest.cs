namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the GetTask operation.
/// </summary>
public sealed record GetTaskRequest
{
    /// <summary>
    /// The ID of the task
    /// </summary>
    public required int Id { get; init; }
}
