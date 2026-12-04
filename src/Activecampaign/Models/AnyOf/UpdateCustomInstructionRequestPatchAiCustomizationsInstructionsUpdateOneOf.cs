using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

/// <summary>
/// At least one of custom_instruction or is_enabled must be provided.
/// </summary>
[JsonConverter(typeof(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOfConverter))]
public record UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf
{
    private readonly Optional<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction> _updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue;

    private readonly Optional<UpdateCustomInstructionRequest> _updateCustomInstructionRequestValue;

    private readonly Optional<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate> _updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf(Optional<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction> updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue,
        Optional<UpdateCustomInstructionRequest> updateCustomInstructionRequestValue,
        Optional<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate> updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue,
        Optional<UnknownArm> unknownValue)
    {
        _updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue =
            updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue;
        _updateCustomInstructionRequestValue = updateCustomInstructionRequestValue;
        _updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue =
            updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue;
        _unknownValue = unknownValue;
    }

    public static UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction value) =>
        new(
            Optional<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction>.Some(
                value),
            default,
            default,
            default);

    public static UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf UpdateCustomInstructionRequest(UpdateCustomInstructionRequest value) =>
        new(default, Optional<UpdateCustomInstructionRequest>.Some(value), default, default);

    public static UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate value) =>
        new(
            default,
            default,
            Optional<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate>.Some(value),
            default);

    internal static UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction([NotNullWhen(true)] out UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction? value) =>
        _updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue.TryGetValue(
            out value);

    public bool TryGetUpdateCustomInstructionRequest([NotNullWhen(true)] out UpdateCustomInstructionRequest? value) =>
        _updateCustomInstructionRequestValue.TryGetValue(out value);

    public bool TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate([NotNullWhen(true)] out UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate? value) =>
        _updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction value) =>
        UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(value);

    public static implicit operator UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf(UpdateCustomInstructionRequest value) =>
        UpdateCustomInstructionRequest(value);

    public static implicit operator UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate value) =>
        UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(value);

    public TResult Match<TResult>(Func<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction, TResult> onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction,
        Func<UpdateCustomInstructionRequest, TResult> onUpdateCustomInstructionRequest,
        Func<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate, TResult> onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
                out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue) => onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue),
            _ when TryGetUpdateCustomInstructionRequest(
                out var updateCustomInstructionRequestValue) => onUpdateCustomInstructionRequest(
                updateCustomInstructionRequestValue),
            _ when TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
                out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue) => onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf)} holds no value.")
        };

    public void Match(Action<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction> onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction,
        Action<UpdateCustomInstructionRequest> onUpdateCustomInstructionRequest,
        Action<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate> onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate,
        Action<JsonElement> otherwise)
    {
        if (TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue)) onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
            updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue);
        else if (TryGetUpdateCustomInstructionRequest(
            out var updateCustomInstructionRequestValue)) onUpdateCustomInstructionRequest(
            updateCustomInstructionRequestValue);
        else if (TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue)) onUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
            updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf)} holds no value.");
    }

    public virtual bool Equals(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
                out var value) => other.TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUpdateCustomInstructionRequest(out var value) => other.TryGetUpdateCustomInstructionRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
                out var value) => other.TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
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

        if (TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue))
        {
            hash.Add(0);
            hash.AddValue(
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue);
        }
        else if (TryGetUpdateCustomInstructionRequest(out var updateCustomInstructionRequestValue))
        {
            hash.Add(1);
            hash.AddValue(updateCustomInstructionRequestValue);
        }
        else if (TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue))
        {
            hash.Add(2);
            hash.AddValue(updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOfConverter : JsonConverter<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf>
{
    public override UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction>(
            root,
            options,
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue))
        {
            return UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf.UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue);
        }
        if (JsonSerializer.TryDeserialize<UpdateCustomInstructionRequest>(
            root,
            options,
            out var updateCustomInstructionRequestValue))
        {
            return UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf.UpdateCustomInstructionRequest(
                updateCustomInstructionRequestValue);
        }
        if (JsonSerializer.TryDeserialize<UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate>(
            root,
            options,
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue))
        {
            return UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf.UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue);
        }
        return UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction(
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue))
        {
            JsonSerializer.Serialize(
                writer,
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstructionValue,
                options);
        }
        else if (value.TryGetUpdateCustomInstructionRequest(out var updateCustomInstructionRequestValue))
        {
            JsonSerializer.Serialize(writer, updateCustomInstructionRequestValue, options);
        }
        else if (value.TryGetUpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate(
            out var updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue))
        {
            JsonSerializer.Serialize(
                writer,
                updateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateValue,
                options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf)} contains no valid value to serialize.");
        }
    }
}
