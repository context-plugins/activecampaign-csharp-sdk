using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveASecondaryContactError : ApiError
{
    private readonly Optional<ContactDeals404ErrorModel> _contactDeals404ErrorModelValue;

    private RetrieveASecondaryContactError(Optional<ContactDeals404ErrorModel> contactDeals404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactDeals404ErrorModelValue = contactDeals404ErrorModelValue;
    }

    private static RetrieveASecondaryContactError AsContactDeals404ErrorModel(ContactDeals404ErrorModel value) =>
        new(Optional<ContactDeals404ErrorModel>.Some(value), default);

    private static RetrieveASecondaryContactError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactDeals404ErrorModel([NotNullWhen(true)] out ContactDeals404ErrorModel? value) =>
        _contactDeals404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactDeals404ErrorModel, TResult> onContactDeals404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactDeals404ErrorModel(
                out var contactDeals404ErrorModelValue) => onContactDeals404ErrorModel(contactDeals404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveASecondaryContactError)} holds no value.")
        };

    public void Match(Action<ContactDeals404ErrorModel> onContactDeals404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetContactDeals404ErrorModel(out var contactDeals404ErrorModelValue)) onContactDeals404ErrorModel(
            contactDeals404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveASecondaryContactError)} holds no value.");
    }

    private static Task<RetrieveASecondaryContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactDeals404ErrorModel>().As(AsContactDeals404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveASecondaryContactError> Response { get; } = new(Create);
}
