using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUserConverter))]
public record DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser
{
    private readonly Optional<MissingDealIdsParameter> _missingDealIdsParameterValue;

    private readonly Optional<NonExistingUser> _nonExistingUserValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser(Optional<MissingDealIdsParameter> missingDealIdsParameterValue,
        Optional<NonExistingUser> nonExistingUserValue,
        Optional<UnknownArm> unknownValue)
    {
        _missingDealIdsParameterValue = missingDealIdsParameterValue;
        _nonExistingUserValue = nonExistingUserValue;
        _unknownValue = unknownValue;
    }

    public static DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser MissingDealIdsParameter(MissingDealIdsParameter value) =>
        new(Optional<MissingDealIdsParameter>.Some(value), default, default);

    public static DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser NonExistingUser(NonExistingUser value) =>
        new(default, Optional<NonExistingUser>.Some(value), default);

    internal static DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetMissingDealIdsParameter([NotNullWhen(true)] out MissingDealIdsParameter? value) =>
        _missingDealIdsParameterValue.TryGetValue(out value);

    public bool TryGetNonExistingUser([NotNullWhen(true)] out NonExistingUser? value) =>
        _nonExistingUserValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser(MissingDealIdsParameter value) =>
        MissingDealIdsParameter(value);

    public static implicit operator DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser(NonExistingUser value) =>
        NonExistingUser(value);

    public TResult Match<TResult>(Func<MissingDealIdsParameter, TResult> onMissingDealIdsParameter,
        Func<NonExistingUser, TResult> onNonExistingUser,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMissingDealIdsParameter(out var missingDealIdsParameterValue) => onMissingDealIdsParameter(
                missingDealIdsParameterValue),
            _ when TryGetNonExistingUser(out var nonExistingUserValue) => onNonExistingUser(nonExistingUserValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser)} holds no value.")
        };

    public void Match(Action<MissingDealIdsParameter> onMissingDealIdsParameter,
        Action<NonExistingUser> onNonExistingUser,
        Action<JsonElement> otherwise)
    {
        if (TryGetMissingDealIdsParameter(out var missingDealIdsParameterValue)) onMissingDealIdsParameter(
            missingDealIdsParameterValue);
        else if (TryGetNonExistingUser(out var nonExistingUserValue)) onNonExistingUser(nonExistingUserValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser)} holds no value.");
    }

    public virtual bool Equals(DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetMissingDealIdsParameter(out var value) => other.TryGetMissingDealIdsParameter(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetNonExistingUser(out var value) => other.TryGetNonExistingUser(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetMissingDealIdsParameter(out var missingDealIdsParameterValue))
        {
            hash.Add(0);
            hash.AddValue(missingDealIdsParameterValue);
        }
        else if (TryGetNonExistingUser(out var nonExistingUserValue))
        {
            hash.Add(1);
            hash.AddValue(nonExistingUserValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUserConverter : JsonConverter<DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser>
{
    public override DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<MissingDealIdsParameter>(root, options, out var missingDealIdsParameterValue))
        {
            return DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser.MissingDealIdsParameter(
                missingDealIdsParameterValue);
        }
        if (JsonSerializer.TryDeserialize<NonExistingUser>(root, options, out var nonExistingUserValue))
        {
            return DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser.NonExistingUser(
                nonExistingUserValue);
        }
        return DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser value,
        JsonSerializerOptions options)
    {
        if (value.TryGetMissingDealIdsParameter(out var missingDealIdsParameterValue))
        {
            JsonSerializer.Serialize(writer, missingDealIdsParameterValue, options);
        }
        else if (value.TryGetNonExistingUser(out var nonExistingUserValue))
        {
            JsonSerializer.Serialize(writer, nonExistingUserValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DealGroupGetInaccessibleDealGroupsResponseRetrieveInaccessiblePipelinesByUser)} contains no valid value to serialize.");
        }
    }
}
