using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateTask operation.
/// </summary>
public sealed record UpdateTaskRequest
{
    /// <summary>
    /// The ID of the task
    /// </summary>
    public required int Id { get; init; }

    public DealTasksRequestUpdateTask? Body { get; init; }
}
