using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ViolationsConverter))]
public record Violations
{
    private readonly Optional<IReadOnlyList<ApiViolation>?> _listOfApiViolationValue;

    private readonly Optional<IReadOnlyDictionary<string, ApiViolation>?> _mapOfApiViolationValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Violations(Optional<IReadOnlyList<ApiViolation>?> listOfApiViolationValue,
        Optional<IReadOnlyDictionary<string, ApiViolation>?> mapOfApiViolationValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfApiViolationValue = listOfApiViolationValue;
        _mapOfApiViolationValue = mapOfApiViolationValue;
        _unknownValue = unknownValue;
    }

    public static Violations ListOfApiViolation(IReadOnlyList<ApiViolation>? value) =>
        new(Optional<IReadOnlyList<ApiViolation>?>.Some(value), default, default);

    public static Violations MapOfApiViolation(IReadOnlyDictionary<string, ApiViolation>? value) =>
        new(default, Optional<IReadOnlyDictionary<string, ApiViolation>?>.Some(value?.ToOrdinalDictionary()), default);

    internal static Violations Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfApiViolation(out IReadOnlyList<ApiViolation>? value) =>
        _listOfApiViolationValue.TryGetValue(out value);

    public bool TryGetMapOfApiViolation(out IReadOnlyDictionary<string, ApiViolation>? value) =>
        _mapOfApiViolationValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<ApiViolation>?, TResult> onListOfApiViolation,
        Func<IReadOnlyDictionary<string, ApiViolation>?, TResult> onMapOfApiViolation,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfApiViolation(out var listOfApiViolationValue) => onListOfApiViolation(
                listOfApiViolationValue),
            _ when TryGetMapOfApiViolation(out var mapOfApiViolationValue) => onMapOfApiViolation(
                mapOfApiViolationValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Violations)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<ApiViolation>?> onListOfApiViolation,
        Action<IReadOnlyDictionary<string, ApiViolation>?> onMapOfApiViolation,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfApiViolation(out var listOfApiViolationValue)) onListOfApiViolation(listOfApiViolationValue);
        else if (TryGetMapOfApiViolation(out var mapOfApiViolationValue)) onMapOfApiViolation(mapOfApiViolationValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Violations)} holds no value.");
    }

    public virtual bool Equals(Violations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfApiViolation(out var value) => other.TryGetListOfApiViolation(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfApiViolation(out var value) => other.TryGetMapOfApiViolation(out var otherValue)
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

        if (TryGetListOfApiViolation(out var listOfApiViolationValue))
        {
            hash.Add(0);
            hash.AddValue(listOfApiViolationValue);
        }
        else if (TryGetMapOfApiViolation(out var mapOfApiViolationValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfApiViolationValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ViolationsConverter : JsonConverter<Violations>
{
    public override Violations Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ApiViolation>?>(root, options, out var listOfApiViolationValue))
        {
            return Violations.ListOfApiViolation(listOfApiViolationValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, ApiViolation>?>(
            root,
            options,
            out var mapOfApiViolationValue))
        {
            return Violations.MapOfApiViolation(mapOfApiViolationValue);
        }
        return Violations.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Violations value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfApiViolation(out var listOfApiViolationValue))
        {
            JsonSerializer.Serialize(writer, listOfApiViolationValue, options);
        }
        else if (value.TryGetMapOfApiViolation(out var mapOfApiViolationValue))
        {
            JsonSerializer.Serialize(writer, mapOfApiViolationValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Violations)} contains no valid value to serialize.");
        }
    }
}
