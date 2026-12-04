using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(BodyTypeConverter))]
public record BodyType
{
    private readonly Optional<MessageTypeEnum> _messageTypeEnumValue;

    private readonly Optional<BlankEnum> _blankEnumValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private BodyType(Optional<MessageTypeEnum> messageTypeEnumValue,
        Optional<BlankEnum> blankEnumValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _messageTypeEnumValue = messageTypeEnumValue;
        _blankEnumValue = blankEnumValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static BodyType MessageTypeEnum(MessageTypeEnum value) =>
        new(Optional<MessageTypeEnum>.Some(value), default, default, default);

    public static BodyType BlankEnum(BlankEnum value) =>
        new(default, Optional<BlankEnum>.Some(value), default, default);

    public static BodyType JsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default);

    internal static BodyType Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetMessageTypeEnum([NotNullWhen(true)] out MessageTypeEnum? value) =>
        _messageTypeEnumValue.TryGetValue(out value);

    public bool TryGetBlankEnum([NotNullWhen(true)] out BlankEnum? value) => _blankEnumValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator BodyType(MessageTypeEnum value) => MessageTypeEnum(value);

    public static implicit operator BodyType(BlankEnum value) => BlankEnum(value);

    public TResult Match<TResult>(Func<MessageTypeEnum, TResult> onMessageTypeEnum,
        Func<BlankEnum, TResult> onBlankEnum,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMessageTypeEnum(out var messageTypeEnumValue) => onMessageTypeEnum(messageTypeEnumValue),
            _ when TryGetBlankEnum(out var blankEnumValue) => onBlankEnum(blankEnumValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(BodyType)} holds no value.")
        };

    public void Match(Action<MessageTypeEnum> onMessageTypeEnum,
        Action<BlankEnum> onBlankEnum,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetMessageTypeEnum(out var messageTypeEnumValue)) onMessageTypeEnum(messageTypeEnumValue);
        else if (TryGetBlankEnum(out var blankEnumValue)) onBlankEnum(blankEnumValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(BodyType)} holds no value.");
    }

    public virtual bool Equals(BodyType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetMessageTypeEnum(out var value) => other.TryGetMessageTypeEnum(out var otherValue)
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

        if (TryGetMessageTypeEnum(out var messageTypeEnumValue))
        {
            hash.Add(0);
            hash.AddValue(messageTypeEnumValue);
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

file sealed class BodyTypeConverter : JsonConverter<BodyType>
{
    public override BodyType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<MessageTypeEnum>(root, options, out var messageTypeEnumValue))
        {
            return BodyType.MessageTypeEnum(messageTypeEnumValue);
        }
        if (JsonSerializer.TryDeserialize<BlankEnum>(root, options, out var blankEnumValue))
        {
            return BodyType.BlankEnum(blankEnumValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return BodyType.JsonElement(jsonElementValue);
        }
        return BodyType.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, BodyType value, JsonSerializerOptions options)
    {
        if (value.TryGetMessageTypeEnum(out var messageTypeEnumValue))
        {
            JsonSerializer.Serialize(writer, messageTypeEnumValue, options);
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
            throw new JsonException($"{nameof(BodyType)} contains no valid value to serialize.");
        }
    }
}
