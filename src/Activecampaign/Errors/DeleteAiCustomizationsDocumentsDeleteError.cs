using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteAiCustomizationsDocumentsDeleteError : ApiError
{
    private readonly Optional<ApiErrorResponseModel> _apiErrorResponseModelValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<RawError> _noContentValue;

    private DeleteAiCustomizationsDocumentsDeleteError(Optional<ApiErrorResponseModel> apiErrorResponseModelValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiErrorResponseModelValue = apiErrorResponseModelValue;
        _jsonElementValue = jsonElementValue;
        _noContentValue = noContentValue;
    }

    private static DeleteAiCustomizationsDocumentsDeleteError AsApiErrorResponseModel(ApiErrorResponseModel value) =>
        new(Optional<ApiErrorResponseModel>.Some(value), default, default, default);

    private static DeleteAiCustomizationsDocumentsDeleteError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default, default);

    private static DeleteAiCustomizationsDocumentsDeleteError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static DeleteAiCustomizationsDocumentsDeleteError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value) =>
        _apiErrorResponseModelValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiErrorResponseModel, TResult> onApiErrorResponseModel,
        Func<JsonElement, TResult> onJsonElement,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiErrorResponseModel(out var apiErrorResponseModelValue) => onApiErrorResponseModel(
                apiErrorResponseModelValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DeleteAiCustomizationsDocumentsDeleteError)} holds no value.")
        };

    public void Match(Action<ApiErrorResponseModel> onApiErrorResponseModel,
        Action<JsonElement> onJsonElement,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiErrorResponseModel(out var apiErrorResponseModelValue)) onApiErrorResponseModel(
            apiErrorResponseModelValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DeleteAiCustomizationsDocumentsDeleteError)} holds no value.");
    }

    private static Task<DeleteAiCustomizationsDocumentsDeleteError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiErrorResponseModel>().As(AsApiErrorResponseModel),
            401 => response.Json<JsonElement>().As(AsJsonElement),
            404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAiCustomizationsDocumentsDeleteError> Response { get; } = new(Create);
}
