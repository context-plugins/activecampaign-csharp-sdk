using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAnEcomorderproductError : ApiError
{
    private readonly Optional<EcomOrderProducts404ErrorRetrieveAnEcomorderproduct> _ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private RetrieveAnEcomorderproductError(Optional<EcomOrderProducts404ErrorRetrieveAnEcomorderproduct> ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue =
            ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
    }

    private static RetrieveAnEcomorderproductError AsEcomOrderProducts404ErrorRetrieveAnEcomorderproduct(EcomOrderProducts404ErrorRetrieveAnEcomorderproduct value) =>
        new(Optional<EcomOrderProducts404ErrorRetrieveAnEcomorderproduct>.Some(value), default, default);

    private static RetrieveAnEcomorderproductError AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default);

    private static RetrieveAnEcomorderproductError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEcomOrderProducts404ErrorRetrieveAnEcomorderproduct([NotNullWhen(true)] out EcomOrderProducts404ErrorRetrieveAnEcomorderproduct? value) =>
        _ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EcomOrderProducts404ErrorRetrieveAnEcomorderproduct, TResult> onEcomOrderProducts404ErrorRetrieveAnEcomorderproduct,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEcomOrderProducts404ErrorRetrieveAnEcomorderproduct(
                out var ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue) => onEcomOrderProducts404ErrorRetrieveAnEcomorderproduct(
                ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAnEcomorderproductError)} holds no value.")
        };

    public void Match(Action<EcomOrderProducts404ErrorRetrieveAnEcomorderproduct> onEcomOrderProducts404ErrorRetrieveAnEcomorderproduct,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<RawError> otherwise)
    {
        if (TryGetEcomOrderProducts404ErrorRetrieveAnEcomorderproduct(
            out var ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue)) onEcomOrderProducts404ErrorRetrieveAnEcomorderproduct(
            ecomOrderProducts404ErrorRetrieveAnEcomorderproductValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAnEcomorderproductError)} holds no value.");
    }

    private static Task<RetrieveAnEcomorderproductError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            404 => response.Json<EcomOrderProducts404ErrorRetrieveAnEcomorderproduct>().As(
                AsEcomOrderProducts404ErrorRetrieveAnEcomorderproduct),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAnEcomorderproductError> Response { get; } = new(Create);
}
