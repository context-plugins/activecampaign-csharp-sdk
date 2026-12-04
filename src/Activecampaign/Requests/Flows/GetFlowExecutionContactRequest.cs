using System;

namespace Activecampaign.Requests.Flows;

/// <summary>
/// The inputs of the GetFlowExecutionContact operation.
/// </summary>
public sealed record GetFlowExecutionContactRequest
{
    /// <summary>
    /// A Flow Execution Contact Id to Retrive.
    /// </summary>
    public required Guid Id { get; init; }
}
