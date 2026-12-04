using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class PostChildAccountsCreateError : ApiError
{
    private readonly Optional<ApiErrorResponseModel> _apiErrorResponseModelValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private PostChildAccountsCreateError(Optional<ApiErrorResponseModel> apiErrorResponseModelValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiErrorResponseModelValue = apiErrorResponseModelValue;
        _jsonElementValue = jsonElementValue;
    }

    private static PostChildAccountsCreateError AsApiErrorResponseModel(ApiErrorResponseModel value) =>
        new(Optional<ApiErrorResponseModel>.Some(value), default, default);

    private static PostChildAccountsCreateError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    private static PostChildAccountsCreateError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value) =>
        _apiErrorResponseModelValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiErrorResponseModel, TResult> onApiErrorResponseModel,
        Func<JsonElement, TResult> onJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiErrorResponseModel(out var apiErrorResponseModelValue) => onApiErrorResponseModel(
                apiErrorResponseModelValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostChildAccountsCreateError)} holds no value.")
        };

    public void Match(Action<ApiErrorResponseModel> onApiErrorResponseModel,
        Action<JsonElement> onJsonElement,
        Action<RawError> otherwise)
    {
        if (TryGetApiErrorResponseModel(out var apiErrorResponseModelValue)) onApiErrorResponseModel(
            apiErrorResponseModelValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostChildAccountsCreateError)} holds no value.");
    }

    private static Task<PostChildAccountsCreateError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 or 422 => response.Json<ApiErrorResponseModel>().As(AsApiErrorResponseModel),
            401 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostChildAccountsCreateError> Response { get; } = new(Create);
}
