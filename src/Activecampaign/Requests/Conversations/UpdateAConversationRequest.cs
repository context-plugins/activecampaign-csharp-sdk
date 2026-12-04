using System;
using System.Collections.Generic;
using Activecampaign.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Conversations;

/// <summary>
/// The inputs of the UpdateAConversation operation.
/// </summary>
public sealed record UpdateAConversationRequest
{
    public required Guid IdTemplate { get; init; }

    /// <summary>
    /// The UUID of the Conversation.
    /// </summary>
    public required string Id { get; init; }

    public required Guid Contact { get; init; }

    /// <summary>
    /// The Users assigned to the Conversation.
    /// </summary>
    public required IReadOnlyList<UserBasicEdit> Assigned { get; init; }

    public required DateTimeOffset CreatedOn { get; init; }

    public required ConversationSourceEnum Source { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>CREATED</c> - Created</description></item>
    ///   <item><description><c>FLOW</c> - Flow</description></item>
    ///   <item><description><c>NEW</c> - New</description></item>
    ///   <item><description><c>IN_PROGRESS</c> - In Progress</description></item>
    ///   <item><description><c>RESOLVED</c> - Resolved</description></item>
    ///   <item><description><c>CLOSED</c> - Closed</description></item>
    /// </list>
    /// </summary>
    public ConversationStatusEnum? Status { get; init; }

    /// <summary>
    /// The Tags assigned to the Conversation.
    /// </summary>
    public IReadOnlyList<ConversationTag>? Tags { get; init; }

    /// <summary>
    /// The ID of the Team assigned to the Conversation.
    /// </summary>
    public int? AssignedTeam { get; init; }

    public int? Channel { get; init; }
}
