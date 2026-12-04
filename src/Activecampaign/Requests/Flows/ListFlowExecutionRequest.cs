using System;

namespace Activecampaign.Requests.Flows;

/// <summary>
/// The inputs of the ListFlowExecution operation.
/// </summary>
public sealed record ListFlowExecutionRequest
{
    /// <summary>
    /// A Flow Id to filter the Flow Executions and only get those from that Flow.
    /// </summary>
    public Guid? Flow { get; init; }

    public Guid? FlowVersion { get; init; }

    /// <summary>
    /// A page number within the paginated result set.
    /// </summary>
    public int? Page { get; init; }

    /// <summary>
    /// You can search with the <c>status</c>, <c>created_by__email</c> fields.
    /// </summary>
    public string? Search { get; init; }
}
