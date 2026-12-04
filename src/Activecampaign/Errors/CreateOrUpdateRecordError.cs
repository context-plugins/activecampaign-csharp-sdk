using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateOrUpdateRecordError : ApiError
{
    private readonly Optional<CustomObjectsRecords400ErrorModel> _customObjectsRecords400ErrorModelValue;

    private readonly Optional<CustomObjectsRecords422ErrorCreateOrUpdateRecord> _customObjectsRecords422ErrorCreateOrUpdateRecordValue;

    private CreateOrUpdateRecordError(Optional<CustomObjectsRecords400ErrorModel> customObjectsRecords400ErrorModelValue,
        Optional<CustomObjectsRecords422ErrorCreateOrUpdateRecord> customObjectsRecords422ErrorCreateOrUpdateRecordValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsRecords400ErrorModelValue = customObjectsRecords400ErrorModelValue;
        _customObjectsRecords422ErrorCreateOrUpdateRecordValue = customObjectsRecords422ErrorCreateOrUpdateRecordValue;
    }

    private static CreateOrUpdateRecordError AsCustomObjectsRecords400ErrorModel(CustomObjectsRecords400ErrorModel value) =>
        new(Optional<CustomObjectsRecords400ErrorModel>.Some(value), default, default);

    private static CreateOrUpdateRecordError AsCustomObjectsRecords422ErrorCreateOrUpdateRecord(CustomObjectsRecords422ErrorCreateOrUpdateRecord value) =>
        new(default, Optional<CustomObjectsRecords422ErrorCreateOrUpdateRecord>.Some(value), default);

    private static CreateOrUpdateRecordError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value) =>
        _customObjectsRecords400ErrorModelValue.TryGetValue(out value);

    public bool TryGetCustomObjectsRecords422ErrorCreateOrUpdateRecord([NotNullWhen(true)] out CustomObjectsRecords422ErrorCreateOrUpdateRecord? value) =>
        _customObjectsRecords422ErrorCreateOrUpdateRecordValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsRecords400ErrorModel, TResult> onCustomObjectsRecords400ErrorModel,
        Func<CustomObjectsRecords422ErrorCreateOrUpdateRecord, TResult> onCustomObjectsRecords422ErrorCreateOrUpdateRecord,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsRecords400ErrorModel(
                out var customObjectsRecords400ErrorModelValue) => onCustomObjectsRecords400ErrorModel(
                customObjectsRecords400ErrorModelValue),
            _ when TryGetCustomObjectsRecords422ErrorCreateOrUpdateRecord(
                out var customObjectsRecords422ErrorCreateOrUpdateRecordValue) => onCustomObjectsRecords422ErrorCreateOrUpdateRecord(
                customObjectsRecords422ErrorCreateOrUpdateRecordValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateOrUpdateRecordError)} holds no value.")
        };

    public void Match(Action<CustomObjectsRecords400ErrorModel> onCustomObjectsRecords400ErrorModel,
        Action<CustomObjectsRecords422ErrorCreateOrUpdateRecord> onCustomObjectsRecords422ErrorCreateOrUpdateRecord,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsRecords400ErrorModel(
            out var customObjectsRecords400ErrorModelValue)) onCustomObjectsRecords400ErrorModel(
            customObjectsRecords400ErrorModelValue);
        else if (TryGetCustomObjectsRecords422ErrorCreateOrUpdateRecord(
            out var customObjectsRecords422ErrorCreateOrUpdateRecordValue)) onCustomObjectsRecords422ErrorCreateOrUpdateRecord(
            customObjectsRecords422ErrorCreateOrUpdateRecordValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateOrUpdateRecordError)} holds no value.");
    }

    private static Task<CreateOrUpdateRecordError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CustomObjectsRecords400ErrorModel>().As(AsCustomObjectsRecords400ErrorModel),
            422 => response.Json<CustomObjectsRecords422ErrorCreateOrUpdateRecord>().As(
                AsCustomObjectsRecords422ErrorCreateOrUpdateRecord),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateOrUpdateRecordError> Response { get; } = new(Create);
}
