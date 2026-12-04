using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(FieldsResponseCreateAContactCustomFieldOneOfConverter))]
public record FieldsResponseCreateAContactCustomFieldOneOf
{
    private readonly Optional<FieldsResponseCreateAContactCustomField> _fieldsResponseCreateAContactCustomFieldValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private FieldsResponseCreateAContactCustomFieldOneOf(Optional<FieldsResponseCreateAContactCustomField> fieldsResponseCreateAContactCustomFieldValue,
        Optional<UnknownArm> unknownValue)
    {
        _fieldsResponseCreateAContactCustomFieldValue = fieldsResponseCreateAContactCustomFieldValue;
        _unknownValue = unknownValue;
    }

    public static FieldsResponseCreateAContactCustomFieldOneOf FieldsResponseCreateAContactCustomField(FieldsResponseCreateAContactCustomField value) =>
        new(Optional<FieldsResponseCreateAContactCustomField>.Some(value), default);

    internal static FieldsResponseCreateAContactCustomFieldOneOf Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetFieldsResponseCreateAContactCustomField([NotNullWhen(true)] out FieldsResponseCreateAContactCustomField? value) =>
        _fieldsResponseCreateAContactCustomFieldValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator FieldsResponseCreateAContactCustomFieldOneOf(FieldsResponseCreateAContactCustomField value) =>
        FieldsResponseCreateAContactCustomField(value);

    public TResult Match<TResult>(Func<FieldsResponseCreateAContactCustomField, TResult> onFieldsResponseCreateAContactCustomField,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFieldsResponseCreateAContactCustomField(
                out var fieldsResponseCreateAContactCustomFieldValue) => onFieldsResponseCreateAContactCustomField(
                fieldsResponseCreateAContactCustomFieldValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(FieldsResponseCreateAContactCustomFieldOneOf)} holds no value.")
        };

    public void Match(Action<FieldsResponseCreateAContactCustomField> onFieldsResponseCreateAContactCustomField,
        Action<JsonElement> otherwise)
    {
        if (TryGetFieldsResponseCreateAContactCustomField(
            out var fieldsResponseCreateAContactCustomFieldValue)) onFieldsResponseCreateAContactCustomField(
            fieldsResponseCreateAContactCustomFieldValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(FieldsResponseCreateAContactCustomFieldOneOf)} holds no value.");
    }

    public virtual bool Equals(FieldsResponseCreateAContactCustomFieldOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetFieldsResponseCreateAContactCustomField(
                out var value) => other.TryGetFieldsResponseCreateAContactCustomField(out var otherValue)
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

        if (TryGetFieldsResponseCreateAContactCustomField(out var fieldsResponseCreateAContactCustomFieldValue))
        {
            hash.Add(0);
            hash.AddValue(fieldsResponseCreateAContactCustomFieldValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class FieldsResponseCreateAContactCustomFieldOneOfConverter : JsonConverter<FieldsResponseCreateAContactCustomFieldOneOf>
{
    public override FieldsResponseCreateAContactCustomFieldOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<FieldsResponseCreateAContactCustomField>(
            root,
            options,
            out var fieldsResponseCreateAContactCustomFieldValue))
        {
            return FieldsResponseCreateAContactCustomFieldOneOf.FieldsResponseCreateAContactCustomField(
                fieldsResponseCreateAContactCustomFieldValue);
        }
        return FieldsResponseCreateAContactCustomFieldOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        FieldsResponseCreateAContactCustomFieldOneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetFieldsResponseCreateAContactCustomField(out var fieldsResponseCreateAContactCustomFieldValue))
        {
            JsonSerializer.Serialize(writer, fieldsResponseCreateAContactCustomFieldValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(FieldsResponseCreateAContactCustomFieldOneOf)} contains no valid value to serialize.");
        }
    }
}
