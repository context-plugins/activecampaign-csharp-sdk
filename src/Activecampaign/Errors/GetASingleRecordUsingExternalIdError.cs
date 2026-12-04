using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class GetASingleRecordUsingExternalIdError : ApiError
{
    private readonly Optional<RecordsExternal400ErrorGetASingleRecordUsingExternalId> _recordsExternal400ErrorGetASingleRecordUsingExternalIdValue;

    private GetASingleRecordUsingExternalIdError(Optional<RecordsExternal400ErrorGetASingleRecordUsingExternalId> recordsExternal400ErrorGetASingleRecordUsingExternalIdValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _recordsExternal400ErrorGetASingleRecordUsingExternalIdValue =
            recordsExternal400ErrorGetASingleRecordUsingExternalIdValue;
    }

    private static GetASingleRecordUsingExternalIdError AsRecordsExternal400ErrorGetASingleRecordUsingExternalId(RecordsExternal400ErrorGetASingleRecordUsingExternalId value) =>
        new(Optional<RecordsExternal400ErrorGetASingleRecordUsingExternalId>.Some(value), default);

    private static GetASingleRecordUsingExternalIdError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetRecordsExternal400ErrorGetASingleRecordUsingExternalId([NotNullWhen(true)] out RecordsExternal400ErrorGetASingleRecordUsingExternalId? value) =>
        _recordsExternal400ErrorGetASingleRecordUsingExternalIdValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RecordsExternal400ErrorGetASingleRecordUsingExternalId, TResult> onRecordsExternal400ErrorGetASingleRecordUsingExternalId,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetRecordsExternal400ErrorGetASingleRecordUsingExternalId(
                out var recordsExternal400ErrorGetASingleRecordUsingExternalIdValue) => onRecordsExternal400ErrorGetASingleRecordUsingExternalId(
                recordsExternal400ErrorGetASingleRecordUsingExternalIdValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetASingleRecordUsingExternalIdError)} holds no value.")
        };

    public void Match(Action<RecordsExternal400ErrorGetASingleRecordUsingExternalId> onRecordsExternal400ErrorGetASingleRecordUsingExternalId,
        Action<RawError> otherwise)
    {
        if (TryGetRecordsExternal400ErrorGetASingleRecordUsingExternalId(
            out var recordsExternal400ErrorGetASingleRecordUsingExternalIdValue)) onRecordsExternal400ErrorGetASingleRecordUsingExternalId(
            recordsExternal400ErrorGetASingleRecordUsingExternalIdValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetASingleRecordUsingExternalIdError)} holds no value.");
    }

    private static Task<GetASingleRecordUsingExternalIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RecordsExternal400ErrorGetASingleRecordUsingExternalId>().As(
                AsRecordsExternal400ErrorGetASingleRecordUsingExternalId),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetASingleRecordUsingExternalIdError> Response { get; } = new(Create);
}
