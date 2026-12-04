using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateANewContactError : ApiError
{
    private readonly Optional<Contacts404ErrorModel> _contacts404ErrorModelValue;

    private readonly Optional<Contacts422ErrorCreateANewContact> _contacts422ErrorCreateANewContactValue;

    private CreateANewContactError(Optional<Contacts404ErrorModel> contacts404ErrorModelValue,
        Optional<Contacts422ErrorCreateANewContact> contacts422ErrorCreateANewContactValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contacts404ErrorModelValue = contacts404ErrorModelValue;
        _contacts422ErrorCreateANewContactValue = contacts422ErrorCreateANewContactValue;
    }

    private static CreateANewContactError AsContacts404ErrorModel(Contacts404ErrorModel value) =>
        new(Optional<Contacts404ErrorModel>.Some(value), default, default);

    private static CreateANewContactError AsContacts422ErrorCreateANewContact(Contacts422ErrorCreateANewContact value) =>
        new(default, Optional<Contacts422ErrorCreateANewContact>.Some(value), default);

    private static CreateANewContactError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetContacts404ErrorModel([NotNullWhen(true)] out Contacts404ErrorModel? value) =>
        _contacts404ErrorModelValue.TryGetValue(out value);

    public bool TryGetContacts422ErrorCreateANewContact([NotNullWhen(true)] out Contacts422ErrorCreateANewContact? value) =>
        _contacts422ErrorCreateANewContactValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Contacts404ErrorModel, TResult> onContacts404ErrorModel,
        Func<Contacts422ErrorCreateANewContact, TResult> onContacts422ErrorCreateANewContact,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContacts404ErrorModel(out var contacts404ErrorModelValue) => onContacts404ErrorModel(
                contacts404ErrorModelValue),
            _ when TryGetContacts422ErrorCreateANewContact(
                out var contacts422ErrorCreateANewContactValue) => onContacts422ErrorCreateANewContact(
                contacts422ErrorCreateANewContactValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateANewContactError)} holds no value.")
        };

    public void Match(Action<Contacts404ErrorModel> onContacts404ErrorModel,
        Action<Contacts422ErrorCreateANewContact> onContacts422ErrorCreateANewContact,
        Action<RawError> otherwise)
    {
        if (TryGetContacts404ErrorModel(out var contacts404ErrorModelValue)) onContacts404ErrorModel(
            contacts404ErrorModelValue);
        else if (TryGetContacts422ErrorCreateANewContact(
            out var contacts422ErrorCreateANewContactValue)) onContacts422ErrorCreateANewContact(
            contacts422ErrorCreateANewContactValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateANewContactError)} holds no value.");
    }

    private static Task<CreateANewContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Contacts404ErrorModel>().As(AsContacts404ErrorModel),
            422 => response.Json<Contacts422ErrorCreateANewContact>().As(AsContacts422ErrorCreateANewContact),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateANewContactError> Response { get; } = new(Create);
}
