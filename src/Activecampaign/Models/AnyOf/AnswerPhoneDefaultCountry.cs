using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(AnswerPhoneDefaultCountryConverter))]
public record AnswerPhoneDefaultCountry
{
    private readonly Optional<AnswerPhoneDefaultCountryEnum> _answerPhoneDefaultCountryEnumValue;

    private readonly Optional<BlankEnum> _blankEnumValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AnswerPhoneDefaultCountry(Optional<AnswerPhoneDefaultCountryEnum> answerPhoneDefaultCountryEnumValue,
        Optional<BlankEnum> blankEnumValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _answerPhoneDefaultCountryEnumValue = answerPhoneDefaultCountryEnumValue;
        _blankEnumValue = blankEnumValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static AnswerPhoneDefaultCountry AnswerPhoneDefaultCountryEnum(AnswerPhoneDefaultCountryEnum value) =>
        new(Optional<AnswerPhoneDefaultCountryEnum>.Some(value), default, default, default);

    public static AnswerPhoneDefaultCountry BlankEnum(BlankEnum value) =>
        new(default, Optional<BlankEnum>.Some(value), default, default);

    public static AnswerPhoneDefaultCountry JsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default);

    internal static AnswerPhoneDefaultCountry Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAnswerPhoneDefaultCountryEnum([NotNullWhen(true)] out AnswerPhoneDefaultCountryEnum? value) =>
        _answerPhoneDefaultCountryEnumValue.TryGetValue(out value);

    public bool TryGetBlankEnum([NotNullWhen(true)] out BlankEnum? value) => _blankEnumValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AnswerPhoneDefaultCountry(AnswerPhoneDefaultCountryEnum value) =>
        AnswerPhoneDefaultCountryEnum(value);

    public static implicit operator AnswerPhoneDefaultCountry(BlankEnum value) => BlankEnum(value);

    public TResult Match<TResult>(Func<AnswerPhoneDefaultCountryEnum, TResult> onAnswerPhoneDefaultCountryEnum,
        Func<BlankEnum, TResult> onBlankEnum,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnswerPhoneDefaultCountryEnum(
                out var answerPhoneDefaultCountryEnumValue) => onAnswerPhoneDefaultCountryEnum(
                answerPhoneDefaultCountryEnumValue),
            _ when TryGetBlankEnum(out var blankEnumValue) => onBlankEnum(blankEnumValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AnswerPhoneDefaultCountry)} holds no value.")
        };

    public void Match(Action<AnswerPhoneDefaultCountryEnum> onAnswerPhoneDefaultCountryEnum,
        Action<BlankEnum> onBlankEnum,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetAnswerPhoneDefaultCountryEnum(
            out var answerPhoneDefaultCountryEnumValue)) onAnswerPhoneDefaultCountryEnum(
            answerPhoneDefaultCountryEnumValue);
        else if (TryGetBlankEnum(out var blankEnumValue)) onBlankEnum(blankEnumValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AnswerPhoneDefaultCountry)} holds no value.");
    }

    public virtual bool Equals(AnswerPhoneDefaultCountry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAnswerPhoneDefaultCountryEnum(out var value) => other.TryGetAnswerPhoneDefaultCountryEnum(
                    out var otherValue)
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

        if (TryGetAnswerPhoneDefaultCountryEnum(out var answerPhoneDefaultCountryEnumValue))
        {
            hash.Add(0);
            hash.AddValue(answerPhoneDefaultCountryEnumValue);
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

file sealed class AnswerPhoneDefaultCountryConverter : JsonConverter<AnswerPhoneDefaultCountry>
{
    public override AnswerPhoneDefaultCountry Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AnswerPhoneDefaultCountryEnum>(
            root,
            options,
            out var answerPhoneDefaultCountryEnumValue))
        {
            return AnswerPhoneDefaultCountry.AnswerPhoneDefaultCountryEnum(answerPhoneDefaultCountryEnumValue);
        }
        if (JsonSerializer.TryDeserialize<BlankEnum>(root, options, out var blankEnumValue))
        {
            return AnswerPhoneDefaultCountry.BlankEnum(blankEnumValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return AnswerPhoneDefaultCountry.JsonElement(jsonElementValue);
        }
        return AnswerPhoneDefaultCountry.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AnswerPhoneDefaultCountry value, JsonSerializerOptions options)
    {
        if (value.TryGetAnswerPhoneDefaultCountryEnum(out var answerPhoneDefaultCountryEnumValue))
        {
            JsonSerializer.Serialize(writer, answerPhoneDefaultCountryEnumValue, options);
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
            throw new JsonException($"{nameof(AnswerPhoneDefaultCountry)} contains no valid value to serialize.");
        }
    }
}
