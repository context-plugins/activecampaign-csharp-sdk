using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveASchemaError : ApiError
{
    private readonly Optional<CustomObjectsSchemas404ErrorModel> _customObjectsSchemas404ErrorModelValue;

    private RetrieveASchemaError(Optional<CustomObjectsSchemas404ErrorModel> customObjectsSchemas404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsSchemas404ErrorModelValue = customObjectsSchemas404ErrorModelValue;
    }

    private static RetrieveASchemaError AsCustomObjectsSchemas404ErrorModel(CustomObjectsSchemas404ErrorModel value) =>
        new(Optional<CustomObjectsSchemas404ErrorModel>.Some(value), default);

    private static RetrieveASchemaError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsSchemas404ErrorModel([NotNullWhen(true)] out CustomObjectsSchemas404ErrorModel? value) =>
        _customObjectsSchemas404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsSchemas404ErrorModel, TResult> onCustomObjectsSchemas404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsSchemas404ErrorModel(
                out var customObjectsSchemas404ErrorModelValue) => onCustomObjectsSchemas404ErrorModel(
                customObjectsSchemas404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveASchemaError)} holds no value.")
        };

    public void Match(Action<CustomObjectsSchemas404ErrorModel> onCustomObjectsSchemas404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsSchemas404ErrorModel(
            out var customObjectsSchemas404ErrorModelValue)) onCustomObjectsSchemas404ErrorModel(
            customObjectsSchemas404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveASchemaError)} holds no value.");
    }

    private static Task<RetrieveASchemaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<CustomObjectsSchemas404ErrorModel>().As(AsCustomObjectsSchemas404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveASchemaError> Response { get; } = new(Create);
}
