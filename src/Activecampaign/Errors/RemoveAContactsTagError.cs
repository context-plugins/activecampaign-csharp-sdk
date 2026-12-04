using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RemoveAContactsTagError : ApiError
{
    private readonly Optional<ContactTags404ErrorRemoveAContactsTagModel> _contactTags404ErrorRemoveAContactsTagModelValue;

    private RemoveAContactsTagError(Optional<ContactTags404ErrorRemoveAContactsTagModel> contactTags404ErrorRemoveAContactsTagModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactTags404ErrorRemoveAContactsTagModelValue = contactTags404ErrorRemoveAContactsTagModelValue;
    }

    private static RemoveAContactsTagError AsContactTags404ErrorRemoveAContactsTagModel(ContactTags404ErrorRemoveAContactsTagModel value) =>
        new(Optional<ContactTags404ErrorRemoveAContactsTagModel>.Some(value), default);

    private static RemoveAContactsTagError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContactTags404ErrorRemoveAContactsTagModel([NotNullWhen(true)] out ContactTags404ErrorRemoveAContactsTagModel? value) =>
        _contactTags404ErrorRemoveAContactsTagModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactTags404ErrorRemoveAContactsTagModel, TResult> onContactTags404ErrorRemoveAContactsTagModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactTags404ErrorRemoveAContactsTagModel(
                out var contactTags404ErrorRemoveAContactsTagModelValue) => onContactTags404ErrorRemoveAContactsTagModel(
                contactTags404ErrorRemoveAContactsTagModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RemoveAContactsTagError)} holds no value.")
        };

    public void Match(Action<ContactTags404ErrorRemoveAContactsTagModel> onContactTags404ErrorRemoveAContactsTagModel,
        Action<RawError> otherwise)
    {
        if (TryGetContactTags404ErrorRemoveAContactsTagModel(
            out var contactTags404ErrorRemoveAContactsTagModelValue)) onContactTags404ErrorRemoveAContactsTagModel(
            contactTags404ErrorRemoveAContactsTagModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RemoveAContactsTagError)} holds no value.");
    }

    private static Task<RemoveAContactsTagError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactTags404ErrorRemoveAContactsTagModel>().As(
                AsContactTags404ErrorRemoveAContactsTagModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RemoveAContactsTagError> Response { get; } = new(Create);
}
