using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class MoveDealsToAnotherDealStageError : ApiError
{
    private readonly Optional<DealStagesDeals422ErrorMoveDealsToAnotherDealStage> _dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue;

    private MoveDealsToAnotherDealStageError(Optional<DealStagesDeals422ErrorMoveDealsToAnotherDealStage> dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue =
            dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue;
    }

    private static MoveDealsToAnotherDealStageError AsDealStagesDeals422ErrorMoveDealsToAnotherDealStage(DealStagesDeals422ErrorMoveDealsToAnotherDealStage value) =>
        new(Optional<DealStagesDeals422ErrorMoveDealsToAnotherDealStage>.Some(value), default);

    private static MoveDealsToAnotherDealStageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDealStagesDeals422ErrorMoveDealsToAnotherDealStage([NotNullWhen(true)] out DealStagesDeals422ErrorMoveDealsToAnotherDealStage? value) =>
        _dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealStagesDeals422ErrorMoveDealsToAnotherDealStage, TResult> onDealStagesDeals422ErrorMoveDealsToAnotherDealStage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealStagesDeals422ErrorMoveDealsToAnotherDealStage(
                out var dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue) => onDealStagesDeals422ErrorMoveDealsToAnotherDealStage(
                dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(MoveDealsToAnotherDealStageError)} holds no value.")
        };

    public void Match(Action<DealStagesDeals422ErrorMoveDealsToAnotherDealStage> onDealStagesDeals422ErrorMoveDealsToAnotherDealStage,
        Action<RawError> otherwise)
    {
        if (TryGetDealStagesDeals422ErrorMoveDealsToAnotherDealStage(
            out var dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue)) onDealStagesDeals422ErrorMoveDealsToAnotherDealStage(
            dealStagesDeals422ErrorMoveDealsToAnotherDealStageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(MoveDealsToAnotherDealStageError)} holds no value.");
    }

    private static Task<MoveDealsToAnotherDealStageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<DealStagesDeals422ErrorMoveDealsToAnotherDealStage>().As(
                AsDealStagesDeals422ErrorMoveDealsToAnotherDealStage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MoveDealsToAnotherDealStageError> Response { get; } = new(Create);
}
