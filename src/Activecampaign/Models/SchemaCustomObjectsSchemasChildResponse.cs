using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record SchemaCustomObjectsSchemasChildResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentId")]
    public string? ParentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appId")]
    public string? AppId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("visibility")]
    public string? Visibility { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public Labels? Labels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldSchemaCustomObjectsSchemasChildResponse>? Fields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relationships")]
    public IReadOnlyList<RelationshipsSchemaCustomObjectsSchemasChildResponse>? Relationships { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icons")]
    public Icons? Icons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchemaCustomObjectsSchemasChildResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ParentId.ValueEquals(other.ParentId)
            && Slug.ValueEquals(other.Slug)
            && AppId.ValueEquals(other.AppId)
            && Visibility.ValueEquals(other.Visibility)
            && Labels.ValueEquals(other.Labels)
            && Description.ValueEquals(other.Description)
            && Fields.ValueEquals(other.Fields)
            && Relationships.ValueEquals(other.Relationships)
            && Icons.ValueEquals(other.Icons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ParentId);
        hash.AddValue(Slug);
        hash.AddValue(AppId);
        hash.AddValue(Visibility);
        hash.AddValue(Labels);
        hash.AddValue(Description);
        hash.AddValue(Fields);
        hash.AddValue(Relationships);
        hash.AddValue(Icons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
