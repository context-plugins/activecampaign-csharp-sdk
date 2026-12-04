using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class GetASingleRecordError : ApiError
{
    private readonly Optional<CustomObjectsRecords400ErrorModel> _customObjectsRecords400ErrorModelValue;

    private GetASingleRecordError(Optional<CustomObjectsRecords400ErrorModel> customObjectsRecords400ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsRecords400ErrorModelValue = customObjectsRecords400ErrorModelValue;
    }

    private static GetASingleRecordError AsCustomObjectsRecords400ErrorModel(CustomObjectsRecords400ErrorModel value) =>
        new(Optional<CustomObjectsRecords400ErrorModel>.Some(value), default);

    private static GetASingleRecordError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value) =>
        _customObjectsRecords400ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsRecords400ErrorModel, TResult> onCustomObjectsRecords400ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsRecords400ErrorModel(
                out var customObjectsRecords400ErrorModelValue) => onCustomObjectsRecords400ErrorModel(
                customObjectsRecords400ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetASingleRecordError)} holds no value.")
        };

    public void Match(Action<CustomObjectsRecords400ErrorModel> onCustomObjectsRecords400ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsRecords400ErrorModel(
            out var customObjectsRecords400ErrorModelValue)) onCustomObjectsRecords400ErrorModel(
            customObjectsRecords400ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetASingleRecordError)} holds no value.");
    }

    private static Task<GetASingleRecordError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CustomObjectsRecords400ErrorModel>().As(AsCustomObjectsRecords400ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetASingleRecordError> Response { get; } = new(Create);
}
