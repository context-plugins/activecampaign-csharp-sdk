using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record PatchedConversationEdit
{
    /// <summary>
    /// The UUID of the Conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public Guid? Contact { get; init; }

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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public ConversationStatusEnum? Status { get; init; }

    /// <summary>
    /// The Users assigned to the Conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assigned")]
    public IReadOnlyList<UserBasicEdit>? Assigned { get; init; }

    /// <summary>
    /// The Tags assigned to the Conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<ConversationTag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public ConversationSourceEnum? Source { get; init; }

    /// <summary>
    /// The ID of the Team assigned to the Conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assigned_team")]
    public int? AssignedTeam { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channel")]
    public int? Channel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PatchedConversationEdit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Contact.ValueEquals(other.Contact)
            && Status.ValueEquals(other.Status)
            && Assigned.ValueEquals(other.Assigned)
            && Tags.ValueEquals(other.Tags)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && Source.ValueEquals(other.Source)
            && AssignedTeam.ValueEquals(other.AssignedTeam)
            && Channel.ValueEquals(other.Channel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Contact);
        hash.AddValue(Status);
        hash.AddValue(Assigned);
        hash.AddValue(Tags);
        hash.AddValue(CreatedOn);
        hash.AddValue(Source);
        hash.AddValue(AssignedTeam);
        hash.AddValue(Channel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
