using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FlowExecutionCreateRequest
{
    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>LIST</c> - LIST</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("execute_for")]
    public string ExecuteFor { get; } = "LIST";

    /// <summary>
    /// Specify as True if you want this execution to                 close any other running flows or conversations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_priority")]
    public bool? HasPriority { get; init; } = false;

    [JsonPropertyName("contact_list")]
    public required IReadOnlyList<PatchedContactEdit> ContactList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowExecutionCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecuteFor.ValueEquals(other.ExecuteFor)
            && HasPriority.ValueEquals(other.HasPriority)
            && ContactList.ValueEquals(other.ContactList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecuteFor);
        hash.AddValue(HasPriority);
        hash.AddValue(ContactList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
