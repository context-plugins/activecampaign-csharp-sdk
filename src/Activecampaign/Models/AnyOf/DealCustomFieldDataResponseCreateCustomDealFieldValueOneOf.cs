using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(DealCustomFieldDataResponseCreateCustomDealFieldValueOneOfConverter))]
public record DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf
{
    private readonly Optional<DealCustomFieldDataResponseCreateCustomDealFieldValue> _dealCustomFieldDataResponseCreateCustomDealFieldValueValue;

    private readonly Optional<DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList> _dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(Optional<DealCustomFieldDataResponseCreateCustomDealFieldValue> dealCustomFieldDataResponseCreateCustomDealFieldValueValue,
        Optional<DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList> dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue,
        Optional<UnknownArm> unknownValue)
    {
        _dealCustomFieldDataResponseCreateCustomDealFieldValueValue =
            dealCustomFieldDataResponseCreateCustomDealFieldValueValue;
        _dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue =
            dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue;
        _unknownValue = unknownValue;
    }

    public static DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf DealCustomFieldDataResponseCreateCustomDealFieldValue(DealCustomFieldDataResponseCreateCustomDealFieldValue value) =>
        new(Optional<DealCustomFieldDataResponseCreateCustomDealFieldValue>.Some(value), default, default);

    public static DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList value) =>
        new(
            default,
            Optional<DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList>.Some(value),
            default);

    internal static DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue([NotNullWhen(true)] out DealCustomFieldDataResponseCreateCustomDealFieldValue? value) =>
        _dealCustomFieldDataResponseCreateCustomDealFieldValueValue.TryGetValue(out value);

    public bool TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList([NotNullWhen(true)] out DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList? value) =>
        _dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(DealCustomFieldDataResponseCreateCustomDealFieldValue value) =>
        DealCustomFieldDataResponseCreateCustomDealFieldValue(value);

    public static implicit operator DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList value) =>
        DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(value);

    public TResult Match<TResult>(Func<DealCustomFieldDataResponseCreateCustomDealFieldValue, TResult> onDealCustomFieldDataResponseCreateCustomDealFieldValue,
        Func<DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList, TResult> onDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue(
                out var dealCustomFieldDataResponseCreateCustomDealFieldValueValue) => onDealCustomFieldDataResponseCreateCustomDealFieldValue(
                dealCustomFieldDataResponseCreateCustomDealFieldValueValue),
            _ when TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
                out var dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue) => onDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
                dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf)} holds no value.")
        };

    public void Match(Action<DealCustomFieldDataResponseCreateCustomDealFieldValue> onDealCustomFieldDataResponseCreateCustomDealFieldValue,
        Action<DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList> onDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList,
        Action<JsonElement> otherwise)
    {
        if (TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueValue)) onDealCustomFieldDataResponseCreateCustomDealFieldValue(
            dealCustomFieldDataResponseCreateCustomDealFieldValueValue);
        else if (TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue)) onDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
            dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf)} holds no value.");
    }

    public virtual bool Equals(DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue(
                out var value) => other.TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
                out var value) => other.TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
                    out var otherValue)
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

        if (TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueValue))
        {
            hash.Add(0);
            hash.AddValue(dealCustomFieldDataResponseCreateCustomDealFieldValueValue);
        }
        else if (TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue))
        {
            hash.Add(1);
            hash.AddValue(dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DealCustomFieldDataResponseCreateCustomDealFieldValueOneOfConverter : JsonConverter<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf>
{
    public override DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DealCustomFieldDataResponseCreateCustomDealFieldValue>(
            root,
            options,
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueValue))
        {
            return DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf.DealCustomFieldDataResponseCreateCustomDealFieldValue(
                dealCustomFieldDataResponseCreateCustomDealFieldValueValue);
        }
        if (JsonSerializer.TryDeserialize<DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList>(
            root,
            options,
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue))
        {
            return DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf.DealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
                dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue);
        }
        return DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetDealCustomFieldDataResponseCreateCustomDealFieldValue(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueValue))
        {
            JsonSerializer.Serialize(writer, dealCustomFieldDataResponseCreateCustomDealFieldValueValue, options);
        }
        else if (value.TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorList(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue))
        {
            JsonSerializer.Serialize(
                writer,
                dealCustomFieldDataResponseCreateCustomDealFieldValueWithErrorsAsErrorListValue,
                options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf)} contains no valid value to serialize.");
        }
    }
}
