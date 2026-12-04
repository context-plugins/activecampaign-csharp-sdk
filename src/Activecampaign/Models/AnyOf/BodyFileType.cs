using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(BodyFileTypeConverter))]
public record BodyFileType
{
    private readonly Optional<BodyFileTypeEnum> _bodyFileTypeEnumValue;

    private readonly Optional<BlankEnum> _blankEnumValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private BodyFileType(Optional<BodyFileTypeEnum> bodyFileTypeEnumValue,
        Optional<BlankEnum> blankEnumValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _bodyFileTypeEnumValue = bodyFileTypeEnumValue;
        _blankEnumValue = blankEnumValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static BodyFileType BodyFileTypeEnum(BodyFileTypeEnum value) =>
        new(Optional<BodyFileTypeEnum>.Some(value), default, default, default);

    public static BodyFileType BlankEnum(BlankEnum value) =>
        new(default, Optional<BlankEnum>.Some(value), default, default);

    public static BodyFileType JsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default);

    internal static BodyFileType Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBodyFileTypeEnum([NotNullWhen(true)] out BodyFileTypeEnum? value) =>
        _bodyFileTypeEnumValue.TryGetValue(out value);

    public bool TryGetBlankEnum([NotNullWhen(true)] out BlankEnum? value) => _blankEnumValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator BodyFileType(BodyFileTypeEnum value) => BodyFileTypeEnum(value);

    public static implicit operator BodyFileType(BlankEnum value) => BlankEnum(value);

    public TResult Match<TResult>(Func<BodyFileTypeEnum, TResult> onBodyFileTypeEnum,
        Func<BlankEnum, TResult> onBlankEnum,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBodyFileTypeEnum(out var bodyFileTypeEnumValue) => onBodyFileTypeEnum(bodyFileTypeEnumValue),
            _ when TryGetBlankEnum(out var blankEnumValue) => onBlankEnum(blankEnumValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(BodyFileType)} holds no value.")
        };

    public void Match(Action<BodyFileTypeEnum> onBodyFileTypeEnum,
        Action<BlankEnum> onBlankEnum,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetBodyFileTypeEnum(out var bodyFileTypeEnumValue)) onBodyFileTypeEnum(bodyFileTypeEnumValue);
        else if (TryGetBlankEnum(out var blankEnumValue)) onBlankEnum(blankEnumValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(BodyFileType)} holds no value.");
    }

    public virtual bool Equals(BodyFileType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetBodyFileTypeEnum(out var value) => other.TryGetBodyFileTypeEnum(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetBlankEnum(out var value) => other.TryGetBlankEnum(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJsonElement(out var value) => other.TryGetJsonElement(out var otherValue)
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

        if (TryGetBodyFileTypeEnum(out var bodyFileTypeEnumValue))
        {
            hash.Add(0);
            hash.AddValue(bodyFileTypeEnumValue);
        }
        else if (TryGetBlankEnum(out var blankEnumValue))
        {
            hash.Add(1);
            hash.AddValue(blankEnumValue);
        }
        else if (TryGetJsonElement(out var jsonElementValue))
        {
            hash.Add(2);
            hash.AddValue(jsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class BodyFileTypeConverter : JsonConverter<BodyFileType>
{
    public override BodyFileType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<BodyFileTypeEnum>(root, options, out var bodyFileTypeEnumValue))
        {
            return BodyFileType.BodyFileTypeEnum(bodyFileTypeEnumValue);
        }
        if (JsonSerializer.TryDeserialize<BlankEnum>(root, options, out var blankEnumValue))
        {
            return BodyFileType.BlankEnum(blankEnumValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return BodyFileType.JsonElement(jsonElementValue);
        }
        return BodyFileType.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, BodyFileType value, JsonSerializerOptions options)
    {
        if (value.TryGetBodyFileTypeEnum(out var bodyFileTypeEnumValue))
        {
            JsonSerializer.Serialize(writer, bodyFileTypeEnumValue, options);
        }
        else if (value.TryGetBlankEnum(out var blankEnumValue))
        {
            JsonSerializer.Serialize(writer, blankEnumValue, options);
        }
        else if (value.TryGetJsonElement(out var jsonElementValue))
        {
            JsonSerializer.Serialize(writer, jsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(BodyFileType)} contains no valid value to serialize.");
        }
    }
}
