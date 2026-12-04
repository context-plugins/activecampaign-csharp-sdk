using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class ListRecordsCreatedFromASchemaError : ApiError
{
    private readonly Optional<CustomObjectsRecords400ErrorModel> _customObjectsRecords400ErrorModelValue;

    private readonly Optional<CustomObjectsRecords404ErrorListRecordsCreatedFromASchema> _customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue;

    private ListRecordsCreatedFromASchemaError(Optional<CustomObjectsRecords400ErrorModel> customObjectsRecords400ErrorModelValue,
        Optional<CustomObjectsRecords404ErrorListRecordsCreatedFromASchema> customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsRecords400ErrorModelValue = customObjectsRecords400ErrorModelValue;
        _customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue =
            customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue;
    }

    private static ListRecordsCreatedFromASchemaError AsCustomObjectsRecords400ErrorModel(CustomObjectsRecords400ErrorModel value) =>
        new(Optional<CustomObjectsRecords400ErrorModel>.Some(value), default, default);

    private static ListRecordsCreatedFromASchemaError AsCustomObjectsRecords404ErrorListRecordsCreatedFromASchema(CustomObjectsRecords404ErrorListRecordsCreatedFromASchema value) =>
        new(default, Optional<CustomObjectsRecords404ErrorListRecordsCreatedFromASchema>.Some(value), default);

    private static ListRecordsCreatedFromASchemaError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value) =>
        _customObjectsRecords400ErrorModelValue.TryGetValue(out value);

    public bool TryGetCustomObjectsRecords404ErrorListRecordsCreatedFromASchema([NotNullWhen(true)] out CustomObjectsRecords404ErrorListRecordsCreatedFromASchema? value) =>
        _customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsRecords400ErrorModel, TResult> onCustomObjectsRecords400ErrorModel,
        Func<CustomObjectsRecords404ErrorListRecordsCreatedFromASchema, TResult> onCustomObjectsRecords404ErrorListRecordsCreatedFromASchema,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsRecords400ErrorModel(
                out var customObjectsRecords400ErrorModelValue) => onCustomObjectsRecords400ErrorModel(
                customObjectsRecords400ErrorModelValue),
            _ when TryGetCustomObjectsRecords404ErrorListRecordsCreatedFromASchema(
                out var customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue) => onCustomObjectsRecords404ErrorListRecordsCreatedFromASchema(
                customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListRecordsCreatedFromASchemaError)} holds no value.")
        };

    public void Match(Action<CustomObjectsRecords400ErrorModel> onCustomObjectsRecords400ErrorModel,
        Action<CustomObjectsRecords404ErrorListRecordsCreatedFromASchema> onCustomObjectsRecords404ErrorListRecordsCreatedFromASchema,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsRecords400ErrorModel(
            out var customObjectsRecords400ErrorModelValue)) onCustomObjectsRecords400ErrorModel(
            customObjectsRecords400ErrorModelValue);
        else if (TryGetCustomObjectsRecords404ErrorListRecordsCreatedFromASchema(
            out var customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue)) onCustomObjectsRecords404ErrorListRecordsCreatedFromASchema(
            customObjectsRecords404ErrorListRecordsCreatedFromASchemaValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListRecordsCreatedFromASchemaError)} holds no value.");
    }

    private static Task<ListRecordsCreatedFromASchemaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CustomObjectsRecords400ErrorModel>().As(AsCustomObjectsRecords400ErrorModel),
            404 => response.Json<CustomObjectsRecords404ErrorListRecordsCreatedFromASchema>().As(
                AsCustomObjectsRecords404ErrorListRecordsCreatedFromASchema),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListRecordsCreatedFromASchemaError> Response { get; } = new(Create);
}
