using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateAGroupError : ApiError
{
    private readonly Optional<Groups403ErrorModel> _groups403ErrorModelValue;

    private UpdateAGroupError(Optional<Groups403ErrorModel> groups403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _groups403ErrorModelValue = groups403ErrorModelValue;
    }

    private static UpdateAGroupError AsGroups403ErrorModel(Groups403ErrorModel value) =>
        new(Optional<Groups403ErrorModel>.Some(value), default);

    private static UpdateAGroupError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetGroups403ErrorModel([NotNullWhen(true)] out Groups403ErrorModel? value) =>
        _groups403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Groups403ErrorModel, TResult> onGroups403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGroups403ErrorModel(out var groups403ErrorModelValue) => onGroups403ErrorModel(
                groups403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAGroupError)} holds no value.")
        };

    public void Match(Action<Groups403ErrorModel> onGroups403ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetGroups403ErrorModel(out var groups403ErrorModelValue)) onGroups403ErrorModel(
            groups403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAGroupError)} holds no value.");
    }

    private static Task<UpdateAGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Groups403ErrorModel>().As(AsGroups403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAGroupError> Response { get; } = new(Create);
}
