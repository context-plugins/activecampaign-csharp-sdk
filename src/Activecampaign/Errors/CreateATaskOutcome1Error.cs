using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateATaskOutcome1Error : ApiError
{
    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<TasktypeOutcomeRels422ErrorCreateATaskOutcome1> _tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value;

    private CreateATaskOutcome1Error(Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<TasktypeOutcomeRels422ErrorCreateATaskOutcome1> tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value = tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value;
    }

    private static CreateATaskOutcome1Error AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default, default);

    private static CreateATaskOutcome1Error AsTasktypeOutcomeRels422ErrorCreateATaskOutcome1(TasktypeOutcomeRels422ErrorCreateATaskOutcome1 value) =>
        new(default, Optional<TasktypeOutcomeRels422ErrorCreateATaskOutcome1>.Some(value), default);

    private static CreateATaskOutcome1Error AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetTasktypeOutcomeRels422ErrorCreateATaskOutcome1([NotNullWhen(true)] out TasktypeOutcomeRels422ErrorCreateATaskOutcome1? value) =>
        _tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<TasktypeOutcomeRels422ErrorCreateATaskOutcome1, TResult> onTasktypeOutcomeRels422ErrorCreateATaskOutcome1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetTasktypeOutcomeRels422ErrorCreateATaskOutcome1(
                out var tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value) => onTasktypeOutcomeRels422ErrorCreateATaskOutcome1(
                tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateATaskOutcome1Error)} holds no value.")
        };

    public void Match(Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<TasktypeOutcomeRels422ErrorCreateATaskOutcome1> onTasktypeOutcomeRels422ErrorCreateATaskOutcome1,
        Action<RawError> otherwise)
    {
        if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetTasktypeOutcomeRels422ErrorCreateATaskOutcome1(
            out var tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value)) onTasktypeOutcomeRels422ErrorCreateATaskOutcome1(
            tasktypeOutcomeRels422ErrorCreateATaskOutcome1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateATaskOutcome1Error)} holds no value.");
    }

    private static Task<CreateATaskOutcome1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            422 => response.Json<TasktypeOutcomeRels422ErrorCreateATaskOutcome1>().As(
                AsTasktypeOutcomeRels422ErrorCreateATaskOutcome1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateATaskOutcome1Error> Response { get; } = new(Create);
}
