using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Errors;

public sealed class BulkImportContactsError : ApiError
{
    private readonly Optional<ImportBulkImportResponseBulkImportContacts> _importBulkImportResponseBulkImportContactsValue;

    private BulkImportContactsError(Optional<ImportBulkImportResponseBulkImportContacts> importBulkImportResponseBulkImportContactsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _importBulkImportResponseBulkImportContactsValue = importBulkImportResponseBulkImportContactsValue;
    }

    private static BulkImportContactsError AsImportBulkImportResponseBulkImportContacts(ImportBulkImportResponseBulkImportContacts value) =>
        new(Optional<ImportBulkImportResponseBulkImportContacts>.Some(value), default);

    private static BulkImportContactsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetImportBulkImportResponseBulkImportContacts([NotNullWhen(true)] out ImportBulkImportResponseBulkImportContacts? value) =>
        _importBulkImportResponseBulkImportContactsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ImportBulkImportResponseBulkImportContacts, TResult> onImportBulkImportResponseBulkImportContacts,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetImportBulkImportResponseBulkImportContacts(
                out var importBulkImportResponseBulkImportContactsValue) => onImportBulkImportResponseBulkImportContacts(
                importBulkImportResponseBulkImportContactsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BulkImportContactsError)} holds no value.")
        };

    public void Match(Action<ImportBulkImportResponseBulkImportContacts> onImportBulkImportResponseBulkImportContacts,
        Action<RawError> otherwise)
    {
        if (TryGetImportBulkImportResponseBulkImportContacts(
            out var importBulkImportResponseBulkImportContactsValue)) onImportBulkImportResponseBulkImportContacts(
            importBulkImportResponseBulkImportContactsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BulkImportContactsError)} holds no value.");
    }

    private static Task<BulkImportContactsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ImportBulkImportResponseBulkImportContacts>().As(
                AsImportBulkImportResponseBulkImportContacts),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BulkImportContactsError> Response { get; } = new(Create);
}
