using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(TemplateShareResponseConverter))]
public record TemplateShareResponse
{
    private readonly Optional<Success> _successValue;

    private readonly Optional<InvalidTemplateId> _invalidTemplateIdValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TemplateShareResponse(Optional<Success> successValue,
        Optional<InvalidTemplateId> invalidTemplateIdValue,
        Optional<UnknownArm> unknownValue)
    {
        _successValue = successValue;
        _invalidTemplateIdValue = invalidTemplateIdValue;
        _unknownValue = unknownValue;
    }

    public static TemplateShareResponse Success(Success value) => new(Optional<Success>.Some(value), default, default);

    public static TemplateShareResponse InvalidTemplateId(InvalidTemplateId value) =>
        new(default, Optional<InvalidTemplateId>.Some(value), default);

    internal static TemplateShareResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSuccess([NotNullWhen(true)] out Success? value) => _successValue.TryGetValue(out value);

    public bool TryGetInvalidTemplateId([NotNullWhen(true)] out InvalidTemplateId? value) =>
        _invalidTemplateIdValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TemplateShareResponse(Success value) => Success(value);

    public static implicit operator TemplateShareResponse(InvalidTemplateId value) => InvalidTemplateId(value);

    public TResult Match<TResult>(Func<Success, TResult> onSuccess,
        Func<InvalidTemplateId, TResult> onInvalidTemplateId,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSuccess(out var successValue) => onSuccess(successValue),
            _ when TryGetInvalidTemplateId(out var invalidTemplateIdValue) => onInvalidTemplateId(
                invalidTemplateIdValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TemplateShareResponse)} holds no value.")
        };

    public void Match(Action<Success> onSuccess,
        Action<InvalidTemplateId> onInvalidTemplateId,
        Action<JsonElement> otherwise)
    {
        if (TryGetSuccess(out var successValue)) onSuccess(successValue);
        else if (TryGetInvalidTemplateId(out var invalidTemplateIdValue)) onInvalidTemplateId(invalidTemplateIdValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TemplateShareResponse)} holds no value.");
    }

    public virtual bool Equals(TemplateShareResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetSuccess(out var value) => other.TryGetSuccess(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetInvalidTemplateId(out var value) => other.TryGetInvalidTemplateId(out var otherValue)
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

        if (TryGetSuccess(out var successValue))
        {
            hash.Add(0);
            hash.AddValue(successValue);
        }
        else if (TryGetInvalidTemplateId(out var invalidTemplateIdValue))
        {
            hash.Add(1);
            hash.AddValue(invalidTemplateIdValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TemplateShareResponseConverter : JsonConverter<TemplateShareResponse>
{
    public override TemplateShareResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Success>(root, options, out var successValue))
        {
            return TemplateShareResponse.Success(successValue);
        }
        if (JsonSerializer.TryDeserialize<InvalidTemplateId>(root, options, out var invalidTemplateIdValue))
        {
            return TemplateShareResponse.InvalidTemplateId(invalidTemplateIdValue);
        }
        return TemplateShareResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TemplateShareResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetSuccess(out var successValue))
        {
            JsonSerializer.Serialize(writer, successValue, options);
        }
        else if (value.TryGetInvalidTemplateId(out var invalidTemplateIdValue))
        {
            JsonSerializer.Serialize(writer, invalidTemplateIdValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TemplateShareResponse)} contains no valid value to serialize.");
        }
    }
}
