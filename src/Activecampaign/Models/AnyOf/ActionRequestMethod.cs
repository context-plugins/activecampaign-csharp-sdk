using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ActionRequestMethodConverter))]
public record ActionRequestMethod
{
    private readonly Optional<ActionRequestMethodEnum> _actionRequestMethodEnumValue;

    private readonly Optional<BlankEnum> _blankEnumValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ActionRequestMethod(Optional<ActionRequestMethodEnum> actionRequestMethodEnumValue,
        Optional<BlankEnum> blankEnumValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _actionRequestMethodEnumValue = actionRequestMethodEnumValue;
        _blankEnumValue = blankEnumValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ActionRequestMethod ActionRequestMethodEnum(ActionRequestMethodEnum value) =>
        new(Optional<ActionRequestMethodEnum>.Some(value), default, default, default);

    public static ActionRequestMethod BlankEnum(BlankEnum value) =>
        new(default, Optional<BlankEnum>.Some(value), default, default);

    public static ActionRequestMethod JsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default);

    internal static ActionRequestMethod Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetActionRequestMethodEnum([NotNullWhen(true)] out ActionRequestMethodEnum? value) =>
        _actionRequestMethodEnumValue.TryGetValue(out value);

    public bool TryGetBlankEnum([NotNullWhen(true)] out BlankEnum? value) => _blankEnumValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ActionRequestMethod(ActionRequestMethodEnum value) =>
        ActionRequestMethodEnum(value);

    public static implicit operator ActionRequestMethod(BlankEnum value) => BlankEnum(value);

    public TResult Match<TResult>(Func<ActionRequestMethodEnum, TResult> onActionRequestMethodEnum,
        Func<BlankEnum, TResult> onBlankEnum,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetActionRequestMethodEnum(out var actionRequestMethodEnumValue) => onActionRequestMethodEnum(
                actionRequestMethodEnumValue),
            _ when TryGetBlankEnum(out var blankEnumValue) => onBlankEnum(blankEnumValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ActionRequestMethod)} holds no value.")
        };

    public void Match(Action<ActionRequestMethodEnum> onActionRequestMethodEnum,
        Action<BlankEnum> onBlankEnum,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetActionRequestMethodEnum(out var actionRequestMethodEnumValue)) onActionRequestMethodEnum(
            actionRequestMethodEnumValue);
        else if (TryGetBlankEnum(out var blankEnumValue)) onBlankEnum(blankEnumValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ActionRequestMethod)} holds no value.");
    }

    public virtual bool Equals(ActionRequestMethod? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetActionRequestMethodEnum(out var value) => other.TryGetActionRequestMethodEnum(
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

        if (TryGetActionRequestMethodEnum(out var actionRequestMethodEnumValue))
        {
            hash.Add(0);
            hash.AddValue(actionRequestMethodEnumValue);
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

file sealed class ActionRequestMethodConverter : JsonConverter<ActionRequestMethod>
{
    public override ActionRequestMethod Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ActionRequestMethodEnum>(root, options, out var actionRequestMethodEnumValue))
        {
            return ActionRequestMethod.ActionRequestMethodEnum(actionRequestMethodEnumValue);
        }
        if (JsonSerializer.TryDeserialize<BlankEnum>(root, options, out var blankEnumValue))
        {
            return ActionRequestMethod.BlankEnum(blankEnumValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return ActionRequestMethod.JsonElement(jsonElementValue);
        }
        return ActionRequestMethod.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ActionRequestMethod value, JsonSerializerOptions options)
    {
        if (value.TryGetActionRequestMethodEnum(out var actionRequestMethodEnumValue))
        {
            JsonSerializer.Serialize(writer, actionRequestMethodEnumValue, options);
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
            throw new JsonException($"{nameof(ActionRequestMethod)} contains no valid value to serialize.");
        }
    }
}
