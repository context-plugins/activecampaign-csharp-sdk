using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateTask operation.
/// </summary>
public sealed record CreateTaskRequest
{
    public DealTasksRequest? Body { get; init; }
}
