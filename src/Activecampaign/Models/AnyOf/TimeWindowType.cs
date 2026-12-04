using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(TimeWindowTypeConverter))]
public record TimeWindowType
{
    private readonly Optional<TimeWindowTypeEnum> _timeWindowTypeEnumValue;

    private readonly Optional<BlankEnum> _blankEnumValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TimeWindowType(Optional<TimeWindowTypeEnum> timeWindowTypeEnumValue,
        Optional<BlankEnum> blankEnumValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _timeWindowTypeEnumValue = timeWindowTypeEnumValue;
        _blankEnumValue = blankEnumValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static TimeWindowType TimeWindowTypeEnum(TimeWindowTypeEnum value) =>
        new(Optional<TimeWindowTypeEnum>.Some(value), default, default, default);

    public static TimeWindowType BlankEnum(BlankEnum value) =>
        new(default, Optional<BlankEnum>.Some(value), default, default);

    public static TimeWindowType JsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default);

    internal static TimeWindowType Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTimeWindowTypeEnum([NotNullWhen(true)] out TimeWindowTypeEnum? value) =>
        _timeWindowTypeEnumValue.TryGetValue(out value);

    public bool TryGetBlankEnum([NotNullWhen(true)] out BlankEnum? value) => _blankEnumValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TimeWindowType(TimeWindowTypeEnum value) => TimeWindowTypeEnum(value);

    public static implicit operator TimeWindowType(BlankEnum value) => BlankEnum(value);

    public TResult Match<TResult>(Func<TimeWindowTypeEnum, TResult> onTimeWindowTypeEnum,
        Func<BlankEnum, TResult> onBlankEnum,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTimeWindowTypeEnum(out var timeWindowTypeEnumValue) => onTimeWindowTypeEnum(
                timeWindowTypeEnumValue),
            _ when TryGetBlankEnum(out var blankEnumValue) => onBlankEnum(blankEnumValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TimeWindowType)} holds no value.")
        };

    public void Match(Action<TimeWindowTypeEnum> onTimeWindowTypeEnum,
        Action<BlankEnum> onBlankEnum,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetTimeWindowTypeEnum(out var timeWindowTypeEnumValue)) onTimeWindowTypeEnum(timeWindowTypeEnumValue);
        else if (TryGetBlankEnum(out var blankEnumValue)) onBlankEnum(blankEnumValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TimeWindowType)} holds no value.");
    }

    public virtual bool Equals(TimeWindowType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetTimeWindowTypeEnum(out var value) => other.TryGetTimeWindowTypeEnum(out var otherValue)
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

        if (TryGetTimeWindowTypeEnum(out var timeWindowTypeEnumValue))
        {
            hash.Add(0);
            hash.AddValue(timeWindowTypeEnumValue);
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

file sealed class TimeWindowTypeConverter : JsonConverter<TimeWindowType>
{
    public override TimeWindowType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TimeWindowTypeEnum>(root, options, out var timeWindowTypeEnumValue))
        {
            return TimeWindowType.TimeWindowTypeEnum(timeWindowTypeEnumValue);
        }
        if (JsonSerializer.TryDeserialize<BlankEnum>(root, options, out var blankEnumValue))
        {
            return TimeWindowType.BlankEnum(blankEnumValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return TimeWindowType.JsonElement(jsonElementValue);
        }
        return TimeWindowType.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TimeWindowType value, JsonSerializerOptions options)
    {
        if (value.TryGetTimeWindowTypeEnum(out var timeWindowTypeEnumValue))
        {
            JsonSerializer.Serialize(writer, timeWindowTypeEnumValue, options);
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
            throw new JsonException($"{nameof(TimeWindowType)} contains no valid value to serialize.");
        }
    }
}
