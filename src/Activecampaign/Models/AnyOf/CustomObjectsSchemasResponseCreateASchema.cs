using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(CustomObjectsSchemasResponseCreateASchemaConverter))]
public record CustomObjectsSchemasResponseCreateASchema
{
    private readonly Optional<InvalidFieldValue> _invalidFieldValueValue;

    private readonly Optional<SlugConflict> _slugConflictValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CustomObjectsSchemasResponseCreateASchema(Optional<InvalidFieldValue> invalidFieldValueValue,
        Optional<SlugConflict> slugConflictValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidFieldValueValue = invalidFieldValueValue;
        _slugConflictValue = slugConflictValue;
        _unknownValue = unknownValue;
    }

    public static CustomObjectsSchemasResponseCreateASchema InvalidFieldValue(InvalidFieldValue value) =>
        new(Optional<InvalidFieldValue>.Some(value), default, default);

    public static CustomObjectsSchemasResponseCreateASchema SlugConflict(SlugConflict value) =>
        new(default, Optional<SlugConflict>.Some(value), default);

    internal static CustomObjectsSchemasResponseCreateASchema Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidFieldValue([NotNullWhen(true)] out InvalidFieldValue? value) =>
        _invalidFieldValueValue.TryGetValue(out value);

    public bool TryGetSlugConflict([NotNullWhen(true)] out SlugConflict? value) =>
        _slugConflictValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CustomObjectsSchemasResponseCreateASchema(InvalidFieldValue value) =>
        InvalidFieldValue(value);

    public static implicit operator CustomObjectsSchemasResponseCreateASchema(SlugConflict value) =>
        SlugConflict(value);

    public TResult Match<TResult>(Func<InvalidFieldValue, TResult> onInvalidFieldValue,
        Func<SlugConflict, TResult> onSlugConflict,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidFieldValue(out var invalidFieldValueValue) => onInvalidFieldValue(
                invalidFieldValueValue),
            _ when TryGetSlugConflict(out var slugConflictValue) => onSlugConflict(slugConflictValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(CustomObjectsSchemasResponseCreateASchema)} holds no value.")
        };

    public void Match(Action<InvalidFieldValue> onInvalidFieldValue,
        Action<SlugConflict> onSlugConflict,
        Action<JsonElement> otherwise)
    {
        if (TryGetInvalidFieldValue(out var invalidFieldValueValue)) onInvalidFieldValue(invalidFieldValueValue);
        else if (TryGetSlugConflict(out var slugConflictValue)) onSlugConflict(slugConflictValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(CustomObjectsSchemasResponseCreateASchema)} holds no value.");
    }

    public virtual bool Equals(CustomObjectsSchemasResponseCreateASchema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetInvalidFieldValue(out var value) => other.TryGetInvalidFieldValue(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSlugConflict(out var value) => other.TryGetSlugConflict(out var otherValue)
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

        if (TryGetInvalidFieldValue(out var invalidFieldValueValue))
        {
            hash.Add(0);
            hash.AddValue(invalidFieldValueValue);
        }
        else if (TryGetSlugConflict(out var slugConflictValue))
        {
            hash.Add(1);
            hash.AddValue(slugConflictValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CustomObjectsSchemasResponseCreateASchemaConverter : JsonConverter<CustomObjectsSchemasResponseCreateASchema>
{
    public override CustomObjectsSchemasResponseCreateASchema Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidFieldValue>(root, options, out var invalidFieldValueValue))
        {
            return CustomObjectsSchemasResponseCreateASchema.InvalidFieldValue(invalidFieldValueValue);
        }
        if (JsonSerializer.TryDeserialize<SlugConflict>(root, options, out var slugConflictValue))
        {
            return CustomObjectsSchemasResponseCreateASchema.SlugConflict(slugConflictValue);
        }
        return CustomObjectsSchemasResponseCreateASchema.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        CustomObjectsSchemasResponseCreateASchema value,
        JsonSerializerOptions options)
    {
        if (value.TryGetInvalidFieldValue(out var invalidFieldValueValue))
        {
            JsonSerializer.Serialize(writer, invalidFieldValueValue, options);
        }
        else if (value.TryGetSlugConflict(out var slugConflictValue))
        {
            JsonSerializer.Serialize(writer, slugConflictValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(CustomObjectsSchemasResponseCreateASchema)} contains no valid value to serialize.");
        }
    }
}
