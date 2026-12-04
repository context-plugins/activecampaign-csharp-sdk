using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteContactError : ApiError
{
    private readonly Optional<Contacts404ErrorModel> _contacts404ErrorModelValue;

    private DeleteContactError(Optional<Contacts404ErrorModel> contacts404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contacts404ErrorModelValue = contacts404ErrorModelValue;
    }

    private static DeleteContactError AsContacts404ErrorModel(Contacts404ErrorModel value) =>
        new(Optional<Contacts404ErrorModel>.Some(value), default);

    private static DeleteContactError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContacts404ErrorModel([NotNullWhen(true)] out Contacts404ErrorModel? value) =>
        _contacts404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Contacts404ErrorModel, TResult> onContacts404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContacts404ErrorModel(out var contacts404ErrorModelValue) => onContacts404ErrorModel(
                contacts404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteContactError)} holds no value.")
        };

    public void Match(Action<Contacts404ErrorModel> onContacts404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetContacts404ErrorModel(out var contacts404ErrorModelValue)) onContacts404ErrorModel(
            contacts404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteContactError)} holds no value.");
    }

    private static Task<DeleteContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Contacts404ErrorModel>().As(AsContacts404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteContactError> Response { get; } = new(Create);
}
