using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealGroup
{
    /// <summary>
    /// Pipeline's title.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Default currency to assign to new deals that belong to this deal group.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether all user groups have permission to manage this pipeline. Can be either <c>1</c> or <c>0</c>. If <c>1</c>, all user groups can manage this pipeline. If <c>0</c>, only user groups in <c>dealGroup.groups</c> parameter can manage this pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allgroups")]
    public int? Allgroups { get; init; } = 1;

    /// <summary>
    /// Whether new deals get auto-assigned to all users. Can be either <c>1</c> or <c>0</c>. If <c>1</c>, new deals are auto-assigned to all users unless auto-assign is disabled. If <c>0</c>, new deals are auto-assigned to only the users in <c>dealGroup.users</c> parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allusers")]
    public int? Allusers { get; init; } = 0;

    /// <summary>
    /// Deal auto-assign option. Can be one of <c>0</c>, <c>1</c>, and <c>2</c>. If <c>0</c>, auto-assign is disabled. If <c>1</c>, Round Robin method is used to auto-assign new deals. If <c>2</c>, deals are distributed based on deal values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoassign")]
    public int? Autoassign { get; init; } = 1;

    /// <summary>
    /// List of user ids to auto-assign new deals to unless auto-assign option is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("users")]
    public IReadOnlyList<string>? Users { get; init; }

    /// <summary>
    /// List of user group ids to allow managing this pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Currency.ValueEquals(other.Currency)
            && Allgroups.ValueEquals(other.Allgroups)
            && Allusers.ValueEquals(other.Allusers)
            && Autoassign.ValueEquals(other.Autoassign)
            && Users.ValueEquals(other.Users)
            && Groups.ValueEquals(other.Groups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Currency);
        hash.AddValue(Allgroups);
        hash.AddValue(Allusers);
        hash.AddValue(Autoassign);
        hash.AddValue(Users);
        hash.AddValue(Groups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
