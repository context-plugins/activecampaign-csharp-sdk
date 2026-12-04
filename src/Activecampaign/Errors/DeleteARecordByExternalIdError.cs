using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteARecordByExternalIdError : ApiError
{
    private readonly Optional<CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId> _customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue;

    private DeleteARecordByExternalIdError(Optional<CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId> customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue =
            customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue;
    }

    private static DeleteARecordByExternalIdError AsCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId(CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId value) =>
        new(Optional<CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId>.Some(value), default);

    private static DeleteARecordByExternalIdError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId([NotNullWhen(true)] out CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId? value) =>
        _customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId, TResult> onCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId(
                out var customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue) => onCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId(
                customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteARecordByExternalIdError)} holds no value.")
        };

    public void Match(Action<CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId> onCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId(
            out var customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue)) onCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId(
            customObjectsRecordsExternal400ErrorDeleteARecordByExternalIdValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteARecordByExternalIdError)} holds no value.");
    }

    private static Task<DeleteARecordByExternalIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId>().As(
                AsCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteARecordByExternalIdError> Response { get; } = new(Create);
}
