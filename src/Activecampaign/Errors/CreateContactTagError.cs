using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateContactTagError : ApiError
{
    private readonly Optional<ContactTags404ErrorCreateContactTag> _contactTags404ErrorCreateContactTagValue;

    private readonly Optional<ContactTags422ErrorCreateContactTag> _contactTags422ErrorCreateContactTagValue;

    private CreateContactTagError(Optional<ContactTags404ErrorCreateContactTag> contactTags404ErrorCreateContactTagValue,
        Optional<ContactTags422ErrorCreateContactTag> contactTags422ErrorCreateContactTagValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactTags404ErrorCreateContactTagValue = contactTags404ErrorCreateContactTagValue;
        _contactTags422ErrorCreateContactTagValue = contactTags422ErrorCreateContactTagValue;
    }

    private static CreateContactTagError AsContactTags404ErrorCreateContactTag(ContactTags404ErrorCreateContactTag value) =>
        new(Optional<ContactTags404ErrorCreateContactTag>.Some(value), default, default);

    private static CreateContactTagError AsContactTags422ErrorCreateContactTag(ContactTags422ErrorCreateContactTag value) =>
        new(default, Optional<ContactTags422ErrorCreateContactTag>.Some(value), default);

    private static CreateContactTagError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetContactTags404ErrorCreateContactTag([NotNullWhen(true)] out ContactTags404ErrorCreateContactTag? value) =>
        _contactTags404ErrorCreateContactTagValue.TryGetValue(out value);

    public bool TryGetContactTags422ErrorCreateContactTag([NotNullWhen(true)] out ContactTags422ErrorCreateContactTag? value) =>
        _contactTags422ErrorCreateContactTagValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactTags404ErrorCreateContactTag, TResult> onContactTags404ErrorCreateContactTag,
        Func<ContactTags422ErrorCreateContactTag, TResult> onContactTags422ErrorCreateContactTag,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactTags404ErrorCreateContactTag(
                out var contactTags404ErrorCreateContactTagValue) => onContactTags404ErrorCreateContactTag(
                contactTags404ErrorCreateContactTagValue),
            _ when TryGetContactTags422ErrorCreateContactTag(
                out var contactTags422ErrorCreateContactTagValue) => onContactTags422ErrorCreateContactTag(
                contactTags422ErrorCreateContactTagValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateContactTagError)} holds no value.")
        };

    public void Match(Action<ContactTags404ErrorCreateContactTag> onContactTags404ErrorCreateContactTag,
        Action<ContactTags422ErrorCreateContactTag> onContactTags422ErrorCreateContactTag,
        Action<RawError> otherwise)
    {
        if (TryGetContactTags404ErrorCreateContactTag(
            out var contactTags404ErrorCreateContactTagValue)) onContactTags404ErrorCreateContactTag(
            contactTags404ErrorCreateContactTagValue);
        else if (TryGetContactTags422ErrorCreateContactTag(
            out var contactTags422ErrorCreateContactTagValue)) onContactTags422ErrorCreateContactTag(
            contactTags422ErrorCreateContactTagValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateContactTagError)} holds no value.");
    }

    private static Task<CreateContactTagError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactTags404ErrorCreateContactTag>().As(AsContactTags404ErrorCreateContactTag),
            422 => response.Json<ContactTags422ErrorCreateContactTag>().As(AsContactTags422ErrorCreateContactTag),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateContactTagError> Response { get; } = new(Create);
}
