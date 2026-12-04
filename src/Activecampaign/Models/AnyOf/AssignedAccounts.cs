using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(AssignedAccountsConverter))]
public record AssignedAccounts
{
    private readonly Optional<IReadOnlyList<ChildAccountData>?> _listOfChildAccountDataValue;

    private readonly Optional<IReadOnlyDictionary<string, ChildAccountData>?> _mapOfChildAccountDataValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AssignedAccounts(Optional<IReadOnlyList<ChildAccountData>?> listOfChildAccountDataValue,
        Optional<IReadOnlyDictionary<string, ChildAccountData>?> mapOfChildAccountDataValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfChildAccountDataValue = listOfChildAccountDataValue;
        _mapOfChildAccountDataValue = mapOfChildAccountDataValue;
        _unknownValue = unknownValue;
    }

    public static AssignedAccounts ListOfChildAccountData(IReadOnlyList<ChildAccountData>? value) =>
        new(Optional<IReadOnlyList<ChildAccountData>?>.Some(value), default, default);

    public static AssignedAccounts MapOfChildAccountData(IReadOnlyDictionary<string, ChildAccountData>? value) =>
        new(
            default,
            Optional<IReadOnlyDictionary<string, ChildAccountData>?>.Some(value?.ToOrdinalDictionary()),
            default);

    internal static AssignedAccounts Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfChildAccountData(out IReadOnlyList<ChildAccountData>? value) =>
        _listOfChildAccountDataValue.TryGetValue(out value);

    public bool TryGetMapOfChildAccountData(out IReadOnlyDictionary<string, ChildAccountData>? value) =>
        _mapOfChildAccountDataValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<ChildAccountData>?, TResult> onListOfChildAccountData,
        Func<IReadOnlyDictionary<string, ChildAccountData>?, TResult> onMapOfChildAccountData,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfChildAccountData(out var listOfChildAccountDataValue) => onListOfChildAccountData(
                listOfChildAccountDataValue),
            _ when TryGetMapOfChildAccountData(out var mapOfChildAccountDataValue) => onMapOfChildAccountData(
                mapOfChildAccountDataValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AssignedAccounts)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<ChildAccountData>?> onListOfChildAccountData,
        Action<IReadOnlyDictionary<string, ChildAccountData>?> onMapOfChildAccountData,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfChildAccountData(out var listOfChildAccountDataValue)) onListOfChildAccountData(
            listOfChildAccountDataValue);
        else if (TryGetMapOfChildAccountData(out var mapOfChildAccountDataValue)) onMapOfChildAccountData(
            mapOfChildAccountDataValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AssignedAccounts)} holds no value.");
    }

    public virtual bool Equals(AssignedAccounts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfChildAccountData(out var value) => other.TryGetListOfChildAccountData(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfChildAccountData(out var value) => other.TryGetMapOfChildAccountData(out var otherValue)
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

        if (TryGetListOfChildAccountData(out var listOfChildAccountDataValue))
        {
            hash.Add(0);
            hash.AddValue(listOfChildAccountDataValue);
        }
        else if (TryGetMapOfChildAccountData(out var mapOfChildAccountDataValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfChildAccountDataValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AssignedAccountsConverter : JsonConverter<AssignedAccounts>
{
    public override AssignedAccounts Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ChildAccountData>?>(
            root,
            options,
            out var listOfChildAccountDataValue))
        {
            return AssignedAccounts.ListOfChildAccountData(listOfChildAccountDataValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, ChildAccountData>?>(
            root,
            options,
            out var mapOfChildAccountDataValue))
        {
            return AssignedAccounts.MapOfChildAccountData(mapOfChildAccountDataValue);
        }
        return AssignedAccounts.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AssignedAccounts value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfChildAccountData(out var listOfChildAccountDataValue))
        {
            JsonSerializer.Serialize(writer, listOfChildAccountDataValue, options);
        }
        else if (value.TryGetMapOfChildAccountData(out var mapOfChildAccountDataValue))
        {
            JsonSerializer.Serialize(writer, mapOfChildAccountDataValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(AssignedAccounts)} contains no valid value to serialize.");
        }
    }
}
