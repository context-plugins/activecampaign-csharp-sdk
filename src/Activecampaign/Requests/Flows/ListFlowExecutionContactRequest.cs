using System;

namespace Activecampaign.Requests.Flows;

/// <summary>
/// The inputs of the ListFlowExecutionContact operation.
/// </summary>
public sealed record ListFlowExecutionContactRequest
{
    /// <summary>
    /// A Contact Id to filter the Flow Execution Contacts and only get those from that Contact.
    /// </summary>
    public Guid? Contact { get; init; }

    public Guid? ExecutionStepsStepId { get; init; }

    /// <summary>
    /// A Flow Id to filter the Flow Execution Contacts and only get those from that Flow.
    /// </summary>
    public Guid? Flow { get; init; }

    /// <summary>
    /// A Flow Execution Id to filter the Flow Execution Contacts and only get those from that Flow Execution.
    /// </summary>
    public Guid? FlowExecution { get; init; }

    public Guid? FlowVersion { get; init; }

    public Guid? Id { get; init; }

    /// <summary>
    /// A boolean param to filter between active/in progress Flow Execution Contacs.
    /// <para>
    ///  If the parameter is omitted it will respond with Flow Execution Contacts with any <c>status</c>.
    /// </para>
    /// </summary>
    public bool? IsActive { get; init; }

    /// <summary>
    /// A page number within the paginated result set.
    /// </summary>
    public int? Page { get; init; }

    /// <summary>
    /// Number of results to return per page.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// You can search with the <c>contact__phone</c>, <c>contact__first_name</c>, <c>contact__last_name</c>, <c>contact__email</c> fields.
    /// </summary>
    public string? Search { get; init; }
}
