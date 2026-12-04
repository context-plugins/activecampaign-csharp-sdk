using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(AnswerTypeConverter))]
public record AnswerType
{
    private readonly Optional<AnswerTypeEnum> _answerTypeEnumValue;

    private readonly Optional<BlankEnum> _blankEnumValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AnswerType(Optional<AnswerTypeEnum> answerTypeEnumValue,
        Optional<BlankEnum> blankEnumValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _answerTypeEnumValue = answerTypeEnumValue;
        _blankEnumValue = blankEnumValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static AnswerType AnswerTypeEnum(AnswerTypeEnum value) =>
        new(Optional<AnswerTypeEnum>.Some(value), default, default, default);

    public static AnswerType BlankEnum(BlankEnum value) =>
        new(default, Optional<BlankEnum>.Some(value), default, default);

    public static AnswerType JsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default);

    internal static AnswerType Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAnswerTypeEnum([NotNullWhen(true)] out AnswerTypeEnum? value) =>
        _answerTypeEnumValue.TryGetValue(out value);

    public bool TryGetBlankEnum([NotNullWhen(true)] out BlankEnum? value) => _blankEnumValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AnswerType(AnswerTypeEnum value) => AnswerTypeEnum(value);

    public static implicit operator AnswerType(BlankEnum value) => BlankEnum(value);

    public TResult Match<TResult>(Func<AnswerTypeEnum, TResult> onAnswerTypeEnum,
        Func<BlankEnum, TResult> onBlankEnum,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnswerTypeEnum(out var answerTypeEnumValue) => onAnswerTypeEnum(answerTypeEnumValue),
            _ when TryGetBlankEnum(out var blankEnumValue) => onBlankEnum(blankEnumValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AnswerType)} holds no value.")
        };

    public void Match(Action<AnswerTypeEnum> onAnswerTypeEnum,
        Action<BlankEnum> onBlankEnum,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetAnswerTypeEnum(out var answerTypeEnumValue)) onAnswerTypeEnum(answerTypeEnumValue);
        else if (TryGetBlankEnum(out var blankEnumValue)) onBlankEnum(blankEnumValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AnswerType)} holds no value.");
    }

    public virtual bool Equals(AnswerType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAnswerTypeEnum(out var value) => other.TryGetAnswerTypeEnum(out var otherValue)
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

        if (TryGetAnswerTypeEnum(out var answerTypeEnumValue))
        {
            hash.Add(0);
            hash.AddValue(answerTypeEnumValue);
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

file sealed class AnswerTypeConverter : JsonConverter<AnswerType>
{
    public override AnswerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AnswerTypeEnum>(root, options, out var answerTypeEnumValue))
        {
            return AnswerType.AnswerTypeEnum(answerTypeEnumValue);
        }
        if (JsonSerializer.TryDeserialize<BlankEnum>(root, options, out var blankEnumValue))
        {
            return AnswerType.BlankEnum(blankEnumValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return AnswerType.JsonElement(jsonElementValue);
        }
        return AnswerType.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AnswerType value, JsonSerializerOptions options)
    {
        if (value.TryGetAnswerTypeEnum(out var answerTypeEnumValue))
        {
            JsonSerializer.Serialize(writer, answerTypeEnumValue, options);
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
            throw new JsonException($"{nameof(AnswerType)} contains no valid value to serialize.");
        }
    }
}
