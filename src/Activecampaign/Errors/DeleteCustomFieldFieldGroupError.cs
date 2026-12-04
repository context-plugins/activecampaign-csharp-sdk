using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteCustomFieldFieldGroupError : ApiError
{
    private readonly Optional<GroupMembers404ErrorWithErrorsModel> _groupMembers404ErrorWithErrorsModelValue;

    private DeleteCustomFieldFieldGroupError(Optional<GroupMembers404ErrorWithErrorsModel> groupMembers404ErrorWithErrorsModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _groupMembers404ErrorWithErrorsModelValue = groupMembers404ErrorWithErrorsModelValue;
    }

    private static DeleteCustomFieldFieldGroupError AsGroupMembers404ErrorWithErrorsModel(GroupMembers404ErrorWithErrorsModel value) =>
        new(Optional<GroupMembers404ErrorWithErrorsModel>.Some(value), default);

    private static DeleteCustomFieldFieldGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetGroupMembers404ErrorWithErrorsModel([NotNullWhen(true)] out GroupMembers404ErrorWithErrorsModel? value) =>
        _groupMembers404ErrorWithErrorsModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GroupMembers404ErrorWithErrorsModel, TResult> onGroupMembers404ErrorWithErrorsModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGroupMembers404ErrorWithErrorsModel(
                out var groupMembers404ErrorWithErrorsModelValue) => onGroupMembers404ErrorWithErrorsModel(
                groupMembers404ErrorWithErrorsModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteCustomFieldFieldGroupError)} holds no value.")
        };

    public void Match(Action<GroupMembers404ErrorWithErrorsModel> onGroupMembers404ErrorWithErrorsModel,
        Action<RawError> otherwise)
    {
        if (TryGetGroupMembers404ErrorWithErrorsModel(
            out var groupMembers404ErrorWithErrorsModelValue)) onGroupMembers404ErrorWithErrorsModel(
            groupMembers404ErrorWithErrorsModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteCustomFieldFieldGroupError)} holds no value.");
    }

    private static Task<DeleteCustomFieldFieldGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<GroupMembers404ErrorWithErrorsModel>().As(AsGroupMembers404ErrorWithErrorsModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteCustomFieldFieldGroupError> Response { get; } = new(Create);
}
