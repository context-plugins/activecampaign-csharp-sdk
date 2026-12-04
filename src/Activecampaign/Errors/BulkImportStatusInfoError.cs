using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class BulkImportStatusInfoError : ApiError
{
    private readonly Optional<ImportInfo400ErrorBulkImportStatusInfo> _importInfo400ErrorBulkImportStatusInfoValue;

    private BulkImportStatusInfoError(Optional<ImportInfo400ErrorBulkImportStatusInfo> importInfo400ErrorBulkImportStatusInfoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _importInfo400ErrorBulkImportStatusInfoValue = importInfo400ErrorBulkImportStatusInfoValue;
    }

    private static BulkImportStatusInfoError AsImportInfo400ErrorBulkImportStatusInfo(ImportInfo400ErrorBulkImportStatusInfo value) =>
        new(Optional<ImportInfo400ErrorBulkImportStatusInfo>.Some(value), default);

    private static BulkImportStatusInfoError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetImportInfo400ErrorBulkImportStatusInfo([NotNullWhen(true)] out ImportInfo400ErrorBulkImportStatusInfo? value) =>
        _importInfo400ErrorBulkImportStatusInfoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ImportInfo400ErrorBulkImportStatusInfo, TResult> onImportInfo400ErrorBulkImportStatusInfo,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetImportInfo400ErrorBulkImportStatusInfo(
                out var importInfo400ErrorBulkImportStatusInfoValue) => onImportInfo400ErrorBulkImportStatusInfo(
                importInfo400ErrorBulkImportStatusInfoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BulkImportStatusInfoError)} holds no value.")
        };

    public void Match(Action<ImportInfo400ErrorBulkImportStatusInfo> onImportInfo400ErrorBulkImportStatusInfo,
        Action<RawError> otherwise)
    {
        if (TryGetImportInfo400ErrorBulkImportStatusInfo(
            out var importInfo400ErrorBulkImportStatusInfoValue)) onImportInfo400ErrorBulkImportStatusInfo(
            importInfo400ErrorBulkImportStatusInfoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BulkImportStatusInfoError)} holds no value.");
    }

    private static Task<BulkImportStatusInfoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ImportInfo400ErrorBulkImportStatusInfo>().As(AsImportInfo400ErrorBulkImportStatusInfo),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BulkImportStatusInfoError> Response { get; } = new(Create);
}
