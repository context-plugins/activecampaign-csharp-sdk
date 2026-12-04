using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ParametersConverter))]
public record Parameters
{
    private readonly Optional<ParametersApiViolation> _parametersApiViolationValue;

    private readonly Optional<IReadOnlyDictionary<string, string>> _mapOfStringValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Parameters(Optional<ParametersApiViolation> parametersApiViolationValue,
        Optional<IReadOnlyDictionary<string, string>> mapOfStringValue,
        Optional<UnknownArm> unknownValue)
    {
        _parametersApiViolationValue = parametersApiViolationValue;
        _mapOfStringValue = mapOfStringValue;
        _unknownValue = unknownValue;
    }

    public static Parameters ParametersApiViolation(ParametersApiViolation value) =>
        new(Optional<ParametersApiViolation>.Some(value), default, default);

    public static Parameters MapOfString(IReadOnlyDictionary<string, string> value) =>
        new(default, Optional<IReadOnlyDictionary<string, string>>.Some(value.ToOrdinalDictionary()), default);

    internal static Parameters Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetParametersApiViolation([NotNullWhen(true)] out ParametersApiViolation? value) =>
        _parametersApiViolationValue.TryGetValue(out value);

    public bool TryGetMapOfString([NotNullWhen(true)] out IReadOnlyDictionary<string, string>? value) =>
        _mapOfStringValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Parameters(ParametersApiViolation value) => ParametersApiViolation(value);

    public TResult Match<TResult>(Func<ParametersApiViolation, TResult> onParametersApiViolation,
        Func<IReadOnlyDictionary<string, string>, TResult> onMapOfString,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetParametersApiViolation(out var parametersApiViolationValue) => onParametersApiViolation(
                parametersApiViolationValue),
            _ when TryGetMapOfString(out var mapOfStringValue) => onMapOfString(mapOfStringValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Parameters)} holds no value.")
        };

    public void Match(Action<ParametersApiViolation> onParametersApiViolation,
        Action<IReadOnlyDictionary<string, string>> onMapOfString,
        Action<JsonElement> otherwise)
    {
        if (TryGetParametersApiViolation(out var parametersApiViolationValue)) onParametersApiViolation(
            parametersApiViolationValue);
        else if (TryGetMapOfString(out var mapOfStringValue)) onMapOfString(mapOfStringValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Parameters)} holds no value.");
    }

    public virtual bool Equals(Parameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetParametersApiViolation(out var value) => other.TryGetParametersApiViolation(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfString(out var value) => other.TryGetMapOfString(out var otherValue)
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

        if (TryGetParametersApiViolation(out var parametersApiViolationValue))
        {
            hash.Add(0);
            hash.AddValue(parametersApiViolationValue);
        }
        else if (TryGetMapOfString(out var mapOfStringValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfStringValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ParametersConverter : JsonConverter<Parameters>
{
    public override Parameters Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ParametersApiViolation>(root, options, out var parametersApiViolationValue))
        {
            return Parameters.ParametersApiViolation(parametersApiViolationValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, string>>(root, options, out var mapOfStringValue))
        {
            return Parameters.MapOfString(mapOfStringValue);
        }
        return Parameters.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Parameters value, JsonSerializerOptions options)
    {
        if (value.TryGetParametersApiViolation(out var parametersApiViolationValue))
        {
            JsonSerializer.Serialize(writer, parametersApiViolationValue, options);
        }
        else if (value.TryGetMapOfString(out var mapOfStringValue))
        {
            JsonSerializer.Serialize(writer, mapOfStringValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Parameters)} contains no valid value to serialize.");
        }
    }
}
