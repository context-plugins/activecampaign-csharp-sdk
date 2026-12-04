using System;

namespace Activecampaign.Requests.Flows;

/// <summary>
/// The inputs of the GetFlowExecution operation.
/// </summary>
public sealed record GetFlowExecutionRequest
{
    /// <summary>
    /// A Flow Execution Id to retrive.
    /// </summary>
    public required Guid Id { get; init; }
}
