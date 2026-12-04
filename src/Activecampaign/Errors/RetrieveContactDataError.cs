using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactDataError : ApiError
{
    private readonly Optional<ContactsContactData404ErrorRetrieveContactData> _contactsContactData404ErrorRetrieveContactDataValue;

    private RetrieveContactDataError(Optional<ContactsContactData404ErrorRetrieveContactData> contactsContactData404ErrorRetrieveContactDataValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsContactData404ErrorRetrieveContactDataValue = contactsContactData404ErrorRetrieveContactDataValue;
    }

    private static RetrieveContactDataError AsContactsContactData404ErrorRetrieveContactData(ContactsContactData404ErrorRetrieveContactData value) =>
        new(Optional<ContactsContactData404ErrorRetrieveContactData>.Some(value), default);

    private static RetrieveContactDataError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsContactData404ErrorRetrieveContactData([NotNullWhen(true)] out ContactsContactData404ErrorRetrieveContactData? value) =>
        _contactsContactData404ErrorRetrieveContactDataValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsContactData404ErrorRetrieveContactData, TResult> onContactsContactData404ErrorRetrieveContactData,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsContactData404ErrorRetrieveContactData(
                out var contactsContactData404ErrorRetrieveContactDataValue) => onContactsContactData404ErrorRetrieveContactData(
                contactsContactData404ErrorRetrieveContactDataValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactDataError)} holds no value.")
        };

    public void Match(Action<ContactsContactData404ErrorRetrieveContactData> onContactsContactData404ErrorRetrieveContactData,
        Action<RawError> otherwise)
    {
        if (TryGetContactsContactData404ErrorRetrieveContactData(
            out var contactsContactData404ErrorRetrieveContactDataValue)) onContactsContactData404ErrorRetrieveContactData(
            contactsContactData404ErrorRetrieveContactDataValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactDataError)} holds no value.");
    }

    private static Task<RetrieveContactDataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsContactData404ErrorRetrieveContactData>().As(
                AsContactsContactData404ErrorRetrieveContactData),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactDataError> Response { get; } = new(Create);
}
