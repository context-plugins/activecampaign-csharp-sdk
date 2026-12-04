using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

/// <summary>
/// Callback function to notify users when an import is complete.
/// </summary>
public record Callback
{
    /// <summary>
    /// The URL endpoint which the importer will make a request to once the import has completed.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Can be set to either “GET” or “POST”. Determines the type of HTTP request which will be sent to the specified endpoint.
    /// </summary>
    [JsonPropertyName("requestType")]
    public string RequestType { get; init; } = "POST";

    /// <summary>
    /// When set to “true” and the requestType parameter is set to “POST”, the callback will include the number of successes and failures in the originating request, as well as an array of error messages for each failed contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detailed_results")]
    public string? DetailedResults { get; init; } = "true";

    /// <summary>
    /// A list of parameters to include in the callback request. Add each parameter in the form of a key-value pair. For a GET request, each parameter will be appended to the end of the URL in a query string. For a POST request, parameters will be included in the body of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("params")]
    public IReadOnlyList<ParamModel>? Params { get; init; }

    /// <summary>
    /// A list of headers to include in the callback request. Add each header in the form of a key-value pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyList<Header>? Headers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Callback? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && RequestType.ValueEquals(other.RequestType)
            && DetailedResults.ValueEquals(other.DetailedResults)
            && Params.ValueEquals(other.Params)
            && Headers.ValueEquals(other.Headers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(RequestType);
        hash.AddValue(DetailedResults);
        hash.AddValue(Params);
        hash.AddValue(Headers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
