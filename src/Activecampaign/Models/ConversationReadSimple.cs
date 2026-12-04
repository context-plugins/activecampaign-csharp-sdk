using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record ConversationReadSimple
{
    /// <summary>
    /// The UUID of the Conversation.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("contact")]
    public required Guid Contact { get; init; }

    [JsonPropertyName("status")]
    public required ConversationStatusEnum Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The first Message of the Conversation.
    /// </summary>
    [JsonPropertyName("first_message")]
    public required WhatsAppMessageSimple FirstMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Users assigned to the Conversation.
    /// </summary>
    [JsonPropertyName("assigned")]
    public required IReadOnlyList<UserSimple> Assigned
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Tags assigned to the Conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<ConversationTag>? Tags { get; init; }

    [JsonPropertyName("created_on")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("source")]
    public required ConversationSourceEnum Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(ConversationReadSimple? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Contact.ValueEquals(other.Contact)
            && Status.ValueEquals(other.Status)
            && FirstMessage.ValueEquals(other.FirstMessage)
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
        hash.AddValue(FirstMessage);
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
