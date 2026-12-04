using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateNewListError : ApiError
{
    private readonly Optional<Lists403ErrorModel> _lists403ErrorModelValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private CreateNewListError(Optional<Lists403ErrorModel> lists403ErrorModelValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _lists403ErrorModelValue = lists403ErrorModelValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
    }

    private static CreateNewListError AsLists403ErrorModel(Lists403ErrorModel value) =>
        new(Optional<Lists403ErrorModel>.Some(value), default, default);

    private static CreateNewListError AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default);

    private static CreateNewListError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetLists403ErrorModel([NotNullWhen(true)] out Lists403ErrorModel? value) =>
        _lists403ErrorModelValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Lists403ErrorModel, TResult> onLists403ErrorModel,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLists403ErrorModel(out var lists403ErrorModelValue) => onLists403ErrorModel(
                lists403ErrorModelValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateNewListError)} holds no value.")
        };

    public void Match(Action<Lists403ErrorModel> onLists403ErrorModel,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<RawError> otherwise)
    {
        if (TryGetLists403ErrorModel(out var lists403ErrorModelValue)) onLists403ErrorModel(lists403ErrorModelValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateNewListError)} holds no value.");
    }

    private static Task<CreateNewListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            403 => response.Json<Lists403ErrorModel>().As(AsLists403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateNewListError> Response { get; } = new(Create);
}
