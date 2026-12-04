using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record ProfileDocumentResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("filename")]
    public required string Filename
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("file_size_bytes")]
    public required int FileSizeBytes { get; init; }

    [JsonPropertyName("file_extension")]
    public required string FileExtension
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("created_date")]
    public required DateTimeOffset CreatedDate { get; init; }

    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    public virtual bool Equals(ProfileDocumentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Description.ValueEquals(other.Description)
            && Filename.ValueEquals(other.Filename)
            && FileSizeBytes.ValueEquals(other.FileSizeBytes)
            && FileExtension.ValueEquals(other.FileExtension)
            && Status.ValueEquals(other.Status)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && Enabled.ValueEquals(other.Enabled)
            && Tags.ValueEquals(other.Tags);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Description);
        hash.AddValue(Filename);
        hash.AddValue(FileSizeBytes);
        hash.AddValue(FileExtension);
        hash.AddValue(Status);
        hash.AddValue(CreatedDate);
        hash.AddValue(Enabled);
        hash.AddValue(Tags);

        return hash.ToHashCode();
    }
}
