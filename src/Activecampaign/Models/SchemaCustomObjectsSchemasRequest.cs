using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record SchemaCustomObjectsSchemasRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public LabelsSchema? Labels { get; init; }

    /// <summary>
    /// Description of the Schema
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// List of Schema fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldWithSlug>? Fields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relationships")]
    public IReadOnlyList<RelationshipSchema>? Relationships { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchemaCustomObjectsSchemasRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Slug.ValueEquals(other.Slug)
            && Labels.ValueEquals(other.Labels)
            && Description.ValueEquals(other.Description)
            && Fields.ValueEquals(other.Fields)
            && Relationships.ValueEquals(other.Relationships)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Slug);
        hash.AddValue(Labels);
        hash.AddValue(Description);
        hash.AddValue(Fields);
        hash.AddValue(Relationships);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
