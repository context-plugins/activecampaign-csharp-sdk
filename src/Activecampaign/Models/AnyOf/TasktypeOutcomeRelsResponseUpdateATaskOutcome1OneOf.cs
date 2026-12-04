using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfConverter))]
public record TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf
{
    private readonly Optional<TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors> _tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(Optional<TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors> tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue,
        Optional<UnknownArm> unknownValue)
    {
        _tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue =
            tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue;
        _unknownValue = unknownValue;
    }

    public static TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors value) =>
        new(Optional<TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors>.Some(value), default);

    internal static TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors([NotNullWhen(true)] out TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors? value) =>
        _tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors value) =>
        TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(value);

    public TResult Match<TResult>(Func<TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors, TResult> onTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
                out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue) => onTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
                tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf)} holds no value.")
        };

    public void Match(Action<TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors> onTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors,
        Action<JsonElement> otherwise)
    {
        if (TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
            out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue)) onTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
            tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf)} holds no value.");
    }

    public virtual bool Equals(TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
                out var value) => other.TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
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

        if (TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
            out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue))
        {
            hash.Add(0);
            hash.AddValue(tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfConverter : JsonConverter<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf>
{
    public override TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors>(
            root,
            options,
            out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue))
        {
            return TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf.TasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
                tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue);
        }
        return TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrors(
            out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue))
        {
            JsonSerializer.Serialize(writer, tasktypeOutcomeRelsResponseUpdateATaskOutcome1WithErrorsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf)} contains no valid value to serialize.");
        }
    }
}
