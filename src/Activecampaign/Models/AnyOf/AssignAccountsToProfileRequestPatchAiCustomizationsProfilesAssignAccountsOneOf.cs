using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

/// <summary>
/// You cannot provide non-empty accountIds and set assignToAllAccounts to true at the same time.
/// </summary>
[JsonConverter(typeof(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOfConverter))]
public record AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf
{
    private readonly Optional<AssignAccountsToProfileRequest> _assignAccountsToProfileRequestValue;

    private readonly Optional<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts> _assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf(Optional<AssignAccountsToProfileRequest> assignAccountsToProfileRequestValue,
        Optional<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts> assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue,
        Optional<UnknownArm> unknownValue)
    {
        _assignAccountsToProfileRequestValue = assignAccountsToProfileRequestValue;
        _assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue =
            assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue;
        _unknownValue = unknownValue;
    }

    public static AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf AssignAccountsToProfileRequest(AssignAccountsToProfileRequest value) =>
        new(Optional<AssignAccountsToProfileRequest>.Some(value), default, default);

    public static AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts value) =>
        new(
            default,
            Optional<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts>.Some(value),
            default);

    internal static AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAssignAccountsToProfileRequest([NotNullWhen(true)] out AssignAccountsToProfileRequest? value) =>
        _assignAccountsToProfileRequestValue.TryGetValue(out value);

    public bool TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts([NotNullWhen(true)] out AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts? value) =>
        _assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf(AssignAccountsToProfileRequest value) =>
        AssignAccountsToProfileRequest(value);

    public static implicit operator AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts value) =>
        AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(value);

    public TResult Match<TResult>(Func<AssignAccountsToProfileRequest, TResult> onAssignAccountsToProfileRequest,
        Func<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts, TResult> onAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAssignAccountsToProfileRequest(
                out var assignAccountsToProfileRequestValue) => onAssignAccountsToProfileRequest(
                assignAccountsToProfileRequestValue),
            _ when TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
                out var assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue) => onAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
                assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf)} holds no value.")
        };

    public void Match(Action<AssignAccountsToProfileRequest> onAssignAccountsToProfileRequest,
        Action<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts> onAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts,
        Action<JsonElement> otherwise)
    {
        if (TryGetAssignAccountsToProfileRequest(
            out var assignAccountsToProfileRequestValue)) onAssignAccountsToProfileRequest(
            assignAccountsToProfileRequestValue);
        else if (TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
            out var assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue)) onAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
            assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf)} holds no value.");
    }

    public virtual bool Equals(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAssignAccountsToProfileRequest(out var value) => other.TryGetAssignAccountsToProfileRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
                out var value) => other.TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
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

        if (TryGetAssignAccountsToProfileRequest(out var assignAccountsToProfileRequestValue))
        {
            hash.Add(0);
            hash.AddValue(assignAccountsToProfileRequestValue);
        }
        else if (TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
            out var assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue))
        {
            hash.Add(1);
            hash.AddValue(assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOfConverter : JsonConverter<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf>
{
    public override AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AssignAccountsToProfileRequest>(
            root,
            options,
            out var assignAccountsToProfileRequestValue))
        {
            return AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf.AssignAccountsToProfileRequest(
                assignAccountsToProfileRequestValue);
        }
        if (JsonSerializer.TryDeserialize<AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts>(
            root,
            options,
            out var assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue))
        {
            return AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf.AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
                assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue);
        }
        return AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetAssignAccountsToProfileRequest(out var assignAccountsToProfileRequestValue))
        {
            JsonSerializer.Serialize(writer, assignAccountsToProfileRequestValue, options);
        }
        else if (value.TryGetAssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts(
            out var assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue))
        {
            JsonSerializer.Serialize(
                writer,
                assignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsValue,
                options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf)} contains no valid value to serialize.");
        }
    }
}
