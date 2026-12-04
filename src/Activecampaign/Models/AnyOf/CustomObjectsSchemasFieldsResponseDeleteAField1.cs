using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(CustomObjectsSchemasFieldsResponseDeleteAField1Converter))]
public record CustomObjectsSchemasFieldsResponseDeleteAField1
{
    private readonly Optional<Accepted> _acceptedValue;

    private readonly Optional<CustomObjectsSchemasFieldsResponse> _customObjectsSchemasFieldsResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CustomObjectsSchemasFieldsResponseDeleteAField1(Optional<Accepted> acceptedValue,
        Optional<CustomObjectsSchemasFieldsResponse> customObjectsSchemasFieldsResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _acceptedValue = acceptedValue;
        _customObjectsSchemasFieldsResponseValue = customObjectsSchemasFieldsResponseValue;
        _unknownValue = unknownValue;
    }

    public static CustomObjectsSchemasFieldsResponseDeleteAField1 Accepted(Accepted value) =>
        new(Optional<Accepted>.Some(value), default, default);

    public static CustomObjectsSchemasFieldsResponseDeleteAField1 CustomObjectsSchemasFieldsResponse(CustomObjectsSchemasFieldsResponse value) =>
        new(default, Optional<CustomObjectsSchemasFieldsResponse>.Some(value), default);

    internal static CustomObjectsSchemasFieldsResponseDeleteAField1 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAccepted([NotNullWhen(true)] out Accepted? value) => _acceptedValue.TryGetValue(out value);

    public bool TryGetCustomObjectsSchemasFieldsResponse([NotNullWhen(true)] out CustomObjectsSchemasFieldsResponse? value) =>
        _customObjectsSchemasFieldsResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CustomObjectsSchemasFieldsResponseDeleteAField1(Accepted value) => Accepted(value);

    public static implicit operator CustomObjectsSchemasFieldsResponseDeleteAField1(CustomObjectsSchemasFieldsResponse value) =>
        CustomObjectsSchemasFieldsResponse(value);

    public TResult Match<TResult>(Func<Accepted, TResult> onAccepted,
        Func<CustomObjectsSchemasFieldsResponse, TResult> onCustomObjectsSchemasFieldsResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccepted(out var acceptedValue) => onAccepted(acceptedValue),
            _ when TryGetCustomObjectsSchemasFieldsResponse(
                out var customObjectsSchemasFieldsResponseValue) => onCustomObjectsSchemasFieldsResponse(
                customObjectsSchemasFieldsResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(CustomObjectsSchemasFieldsResponseDeleteAField1)} holds no value.")
        };

    public void Match(Action<Accepted> onAccepted,
        Action<CustomObjectsSchemasFieldsResponse> onCustomObjectsSchemasFieldsResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetAccepted(out var acceptedValue)) onAccepted(acceptedValue);
        else if (TryGetCustomObjectsSchemasFieldsResponse(
            out var customObjectsSchemasFieldsResponseValue)) onCustomObjectsSchemasFieldsResponse(
            customObjectsSchemasFieldsResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(CustomObjectsSchemasFieldsResponseDeleteAField1)} holds no value.");
    }

    public virtual bool Equals(CustomObjectsSchemasFieldsResponseDeleteAField1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAccepted(out var value) => other.TryGetAccepted(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCustomObjectsSchemasFieldsResponse(
                out var value) => other.TryGetCustomObjectsSchemasFieldsResponse(out var otherValue)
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

        if (TryGetAccepted(out var acceptedValue))
        {
            hash.Add(0);
            hash.AddValue(acceptedValue);
        }
        else if (TryGetCustomObjectsSchemasFieldsResponse(out var customObjectsSchemasFieldsResponseValue))
        {
            hash.Add(1);
            hash.AddValue(customObjectsSchemasFieldsResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CustomObjectsSchemasFieldsResponseDeleteAField1Converter : JsonConverter<CustomObjectsSchemasFieldsResponseDeleteAField1>
{
    public override CustomObjectsSchemasFieldsResponseDeleteAField1 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Accepted>(root, options, out var acceptedValue))
        {
            return CustomObjectsSchemasFieldsResponseDeleteAField1.Accepted(acceptedValue);
        }
        if (JsonSerializer.TryDeserialize<CustomObjectsSchemasFieldsResponse>(
            root,
            options,
            out var customObjectsSchemasFieldsResponseValue))
        {
            return CustomObjectsSchemasFieldsResponseDeleteAField1.CustomObjectsSchemasFieldsResponse(
                customObjectsSchemasFieldsResponseValue);
        }
        return CustomObjectsSchemasFieldsResponseDeleteAField1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        CustomObjectsSchemasFieldsResponseDeleteAField1 value,
        JsonSerializerOptions options)
    {
        if (value.TryGetAccepted(out var acceptedValue))
        {
            JsonSerializer.Serialize(writer, acceptedValue, options);
        }
        else if (value.TryGetCustomObjectsSchemasFieldsResponse(out var customObjectsSchemasFieldsResponseValue))
        {
            JsonSerializer.Serialize(writer, customObjectsSchemasFieldsResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(CustomObjectsSchemasFieldsResponseDeleteAField1)} contains no valid value to serialize.");
        }
    }
}
