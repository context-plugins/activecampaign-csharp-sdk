using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ParametersApiViolationConverter))]
public record ParametersApiViolation
{
    private readonly Optional<IReadOnlyList<JsonElement>> _listOfJsonElementValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ParametersApiViolation(Optional<IReadOnlyList<JsonElement>> listOfJsonElementValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfJsonElementValue = listOfJsonElementValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ParametersApiViolation ListOfJsonElement(IReadOnlyList<JsonElement> value) =>
        new(Optional<IReadOnlyList<JsonElement>>.Some(value), default, default);

    public static ParametersApiViolation MapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value.ToOrdinalDictionary()), default);

    internal static ParametersApiViolation Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfJsonElement([NotNullWhen(true)] out IReadOnlyList<JsonElement>? value) =>
        _listOfJsonElementValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<JsonElement>, TResult> onListOfJsonElement,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfJsonElement(out var listOfJsonElementValue) => onListOfJsonElement(
                listOfJsonElementValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ParametersApiViolation)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<JsonElement>> onListOfJsonElement,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfJsonElement(out var listOfJsonElementValue)) onListOfJsonElement(listOfJsonElementValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ParametersApiViolation)} holds no value.");
    }

    public virtual bool Equals(ParametersApiViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfJsonElement(out var value) => other.TryGetListOfJsonElement(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfJsonElement(out var value) => other.TryGetMapOfJsonElement(out var otherValue)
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

        if (TryGetListOfJsonElement(out var listOfJsonElementValue))
        {
            hash.Add(0);
            hash.AddValue(listOfJsonElementValue);
        }
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfJsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ParametersApiViolationConverter : JsonConverter<ParametersApiViolation>
{
    public override ParametersApiViolation Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<JsonElement>>(root, options, out var listOfJsonElementValue))
        {
            return ParametersApiViolation.ListOfJsonElement(listOfJsonElementValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, JsonElement>>(
            root,
            options,
            out var mapOfJsonElementValue))
        {
            return ParametersApiViolation.MapOfJsonElement(mapOfJsonElementValue);
        }
        return ParametersApiViolation.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ParametersApiViolation value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfJsonElement(out var listOfJsonElementValue))
        {
            JsonSerializer.Serialize(writer, listOfJsonElementValue, options);
        }
        else if (value.TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            JsonSerializer.Serialize(writer, mapOfJsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ParametersApiViolation)} contains no valid value to serialize.");
        }
    }
}
