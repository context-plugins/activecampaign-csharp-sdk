using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveInaccessiblePipelinesByUserError : ApiError
{
    private readonly Optional<DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser> _dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue;

    private RetrieveInaccessiblePipelinesByUserError(Optional<DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser> dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue =
            dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue;
    }

    private static RetrieveInaccessiblePipelinesByUserError AsDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser(DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser value) =>
        new(
            Optional<DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser>.Some(value),
            default);

    private static RetrieveInaccessiblePipelinesByUserError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser([NotNullWhen(true)] out DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser? value) =>
        _dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser, TResult> onDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser(
                out var dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue) => onDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser(
                dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(RetrieveInaccessiblePipelinesByUserError)} holds no value.")
        };

    public void Match(Action<DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser> onDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser,
        Action<RawError> otherwise)
    {
        if (TryGetDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser(
            out var dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue)) onDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser(
            dealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUserValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveInaccessiblePipelinesByUserError)} holds no value.");
    }

    private static Task<RetrieveInaccessiblePipelinesByUserError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser>().As(
                AsDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveInaccessiblePipelinesByUserError> Response { get; } = new(Create);
}
