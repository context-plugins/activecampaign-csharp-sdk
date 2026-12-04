using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactPlusAppendError : ApiError
{
    private readonly Optional<ContactsPlusAppend404ErrorRetrieveContactPlusAppend> _contactsPlusAppend404ErrorRetrieveContactPlusAppendValue;

    private RetrieveContactPlusAppendError(Optional<ContactsPlusAppend404ErrorRetrieveContactPlusAppend> contactsPlusAppend404ErrorRetrieveContactPlusAppendValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsPlusAppend404ErrorRetrieveContactPlusAppendValue =
            contactsPlusAppend404ErrorRetrieveContactPlusAppendValue;
    }

    private static RetrieveContactPlusAppendError AsContactsPlusAppend404ErrorRetrieveContactPlusAppend(ContactsPlusAppend404ErrorRetrieveContactPlusAppend value) =>
        new(Optional<ContactsPlusAppend404ErrorRetrieveContactPlusAppend>.Some(value), default);

    private static RetrieveContactPlusAppendError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsPlusAppend404ErrorRetrieveContactPlusAppend([NotNullWhen(true)] out ContactsPlusAppend404ErrorRetrieveContactPlusAppend? value) =>
        _contactsPlusAppend404ErrorRetrieveContactPlusAppendValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsPlusAppend404ErrorRetrieveContactPlusAppend, TResult> onContactsPlusAppend404ErrorRetrieveContactPlusAppend,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsPlusAppend404ErrorRetrieveContactPlusAppend(
                out var contactsPlusAppend404ErrorRetrieveContactPlusAppendValue) => onContactsPlusAppend404ErrorRetrieveContactPlusAppend(
                contactsPlusAppend404ErrorRetrieveContactPlusAppendValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactPlusAppendError)} holds no value.")
        };

    public void Match(Action<ContactsPlusAppend404ErrorRetrieveContactPlusAppend> onContactsPlusAppend404ErrorRetrieveContactPlusAppend,
        Action<RawError> otherwise)
    {
        if (TryGetContactsPlusAppend404ErrorRetrieveContactPlusAppend(
            out var contactsPlusAppend404ErrorRetrieveContactPlusAppendValue)) onContactsPlusAppend404ErrorRetrieveContactPlusAppend(
            contactsPlusAppend404ErrorRetrieveContactPlusAppendValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactPlusAppendError)} holds no value.");
    }

    private static Task<RetrieveContactPlusAppendError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsPlusAppend404ErrorRetrieveContactPlusAppend>().As(
                AsContactsPlusAppend404ErrorRetrieveContactPlusAppend),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactPlusAppendError> Response { get; } = new(Create);
}
