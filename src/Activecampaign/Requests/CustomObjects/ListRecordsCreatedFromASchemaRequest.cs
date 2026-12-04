using System.Collections.Generic;

namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the ListRecordsCreatedFromASchema operation.
/// </summary>
public sealed record ListRecordsCreatedFromASchemaRequest
{
    /// <summary>
    /// ID of schema
    /// </summary>
    public required string SchemaId { get; init; }

    /// <summary>
    /// The number of records to return for each call. Maximum value is 100.
    /// </summary>
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Offset index of records to return
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Use ?filters[relationships.{your-contact-relationship}][eq]={contactId} to filter records to a specific contact.
    /// </summary>
    public IReadOnlyList<string>? Filters { get; init; }
}
