using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateASecondaryContactError : ApiError
{
    private readonly Optional<ContactDeals404ErrorModel> _contactDeals404ErrorModelValue;

    private readonly Optional<ContactDeals422ErrorModel> _contactDeals422ErrorModelValue;

    private UpdateASecondaryContactError(Optional<ContactDeals404ErrorModel> contactDeals404ErrorModelValue,
        Optional<ContactDeals422ErrorModel> contactDeals422ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactDeals404ErrorModelValue = contactDeals404ErrorModelValue;
        _contactDeals422ErrorModelValue = contactDeals422ErrorModelValue;
    }

    private static UpdateASecondaryContactError AsContactDeals404ErrorModel(ContactDeals404ErrorModel value) =>
        new(Optional<ContactDeals404ErrorModel>.Some(value), default, default);

    private static UpdateASecondaryContactError AsContactDeals422ErrorModel(ContactDeals422ErrorModel value) =>
        new(default, Optional<ContactDeals422ErrorModel>.Some(value), default);

    private static UpdateASecondaryContactError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetContactDeals404ErrorModel([NotNullWhen(true)] out ContactDeals404ErrorModel? value) =>
        _contactDeals404ErrorModelValue.TryGetValue(out value);

    public bool TryGetContactDeals422ErrorModel([NotNullWhen(true)] out ContactDeals422ErrorModel? value) =>
        _contactDeals422ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactDeals404ErrorModel, TResult> onContactDeals404ErrorModel,
        Func<ContactDeals422ErrorModel, TResult> onContactDeals422ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactDeals404ErrorModel(
                out var contactDeals404ErrorModelValue) => onContactDeals404ErrorModel(contactDeals404ErrorModelValue),
            _ when TryGetContactDeals422ErrorModel(
                out var contactDeals422ErrorModelValue) => onContactDeals422ErrorModel(contactDeals422ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateASecondaryContactError)} holds no value.")
        };

    public void Match(Action<ContactDeals404ErrorModel> onContactDeals404ErrorModel,
        Action<ContactDeals422ErrorModel> onContactDeals422ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetContactDeals404ErrorModel(out var contactDeals404ErrorModelValue)) onContactDeals404ErrorModel(
            contactDeals404ErrorModelValue);
        else if (TryGetContactDeals422ErrorModel(out var contactDeals422ErrorModelValue)) onContactDeals422ErrorModel(
            contactDeals422ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateASecondaryContactError)} holds no value.");
    }

    private static Task<UpdateASecondaryContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactDeals404ErrorModel>().As(AsContactDeals404ErrorModel),
            422 => response.Json<ContactDeals422ErrorModel>().As(AsContactDeals422ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateASecondaryContactError> Response { get; } = new(Create);
}
