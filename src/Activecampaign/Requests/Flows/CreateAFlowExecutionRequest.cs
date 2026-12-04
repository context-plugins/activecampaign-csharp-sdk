using System;
using System.Collections.Generic;
using Activecampaign.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Flows;

/// <summary>
/// The inputs of the CreateAFlowExecution operation.
/// </summary>
public sealed record CreateAFlowExecutionRequest
{
    /// <summary>
    /// A Flow Id to create a Flow Execution.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>LIST</c> - LIST</description></item>
    /// </list>
    /// </summary>
    public required FlowExecutionCreateRequestExecuteForEnum ExecuteFor { get; init; }

    public required IReadOnlyList<PatchedContactEdit> ContactList { get; init; }

    /// <summary>
    /// Specify as True if you want this execution to                 close any other running flows or conversations.
    /// </summary>
    public bool HasPriority { get; init; } = false;
}
