using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateASecondaryContactError : ApiError
{
    private readonly Optional<ContactDeals422ErrorModel> _contactDeals422ErrorModelValue;

    private CreateASecondaryContactError(Optional<ContactDeals422ErrorModel> contactDeals422ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactDeals422ErrorModelValue = contactDeals422ErrorModelValue;
    }

    private static CreateASecondaryContactError AsContactDeals422ErrorModel(ContactDeals422ErrorModel value) =>
        new(Optional<ContactDeals422ErrorModel>.Some(value), default);

    private static CreateASecondaryContactError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactDeals422ErrorModel([NotNullWhen(true)] out ContactDeals422ErrorModel? value) =>
        _contactDeals422ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactDeals422ErrorModel, TResult> onContactDeals422ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactDeals422ErrorModel(
                out var contactDeals422ErrorModelValue) => onContactDeals422ErrorModel(contactDeals422ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateASecondaryContactError)} holds no value.")
        };

    public void Match(Action<ContactDeals422ErrorModel> onContactDeals422ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetContactDeals422ErrorModel(out var contactDeals422ErrorModelValue)) onContactDeals422ErrorModel(
            contactDeals422ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateASecondaryContactError)} holds no value.");
    }

    private static Task<CreateASecondaryContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<ContactDeals422ErrorModel>().As(AsContactDeals422ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateASecondaryContactError> Response { get; } = new(Create);
}
