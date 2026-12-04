using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Errors;

public sealed class UpdateATaskOutcome1Error : ApiError
{
    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf> _tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue;

    private UpdateATaskOutcome1Error(Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf> tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue =
            tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue;
    }

    private static UpdateATaskOutcome1Error AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default, default);

    private static UpdateATaskOutcome1Error AsTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf value) =>
        new(default, Optional<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf>.Some(value), default);

    private static UpdateATaskOutcome1Error AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf([NotNullWhen(true)] out TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf? value) =>
        _tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf, TResult> onTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(
                out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue) => onTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(
                tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateATaskOutcome1Error)} holds no value.")
        };

    public void Match(Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf> onTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf,
        Action<RawError> otherwise)
    {
        if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(
            out var tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue)) onTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf(
            tasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOfValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateATaskOutcome1Error)} holds no value.");
    }

    private static Task<UpdateATaskOutcome1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            422 => response.Json<TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf>().As(
                AsTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateATaskOutcome1Error> Response { get; } = new(Create);
}
