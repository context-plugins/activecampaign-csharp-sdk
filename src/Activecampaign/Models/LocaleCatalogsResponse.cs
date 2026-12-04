using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;

namespace Activecampaign.Models;

public record LocaleCatalogsResponse
{
    /// <summary>
    /// Supported language catalog. Keys are the values to send back on writes (e.g. "english", "german"); values are display labels.
    /// </summary>
    [JsonPropertyName("languages")]
    public required IReadOnlyDictionary<string, string> Languages
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Supported timezone catalog. Keys are the IANA identifiers to send back on writes (e.g. "America/Chicago"); values are display labels.
    /// </summary>
    [JsonPropertyName("timezones")]
    public required IReadOnlyDictionary<string, string> Timezones
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    public virtual bool Equals(LocaleCatalogsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Languages.ValueEquals(other.Languages)
            && Timezones.ValueEquals(other.Timezones);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Languages);
        hash.AddValue(Timezones);

        return hash.ToHashCode();
    }
}
