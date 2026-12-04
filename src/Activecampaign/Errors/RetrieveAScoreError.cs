using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAScoreError : ApiError
{
    private readonly Optional<Scores404ErrorRetrieveAScore> _scores404ErrorRetrieveAScoreValue;

    private RetrieveAScoreError(Optional<Scores404ErrorRetrieveAScore> scores404ErrorRetrieveAScoreValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _scores404ErrorRetrieveAScoreValue = scores404ErrorRetrieveAScoreValue;
    }

    private static RetrieveAScoreError AsScores404ErrorRetrieveAScore(Scores404ErrorRetrieveAScore value) =>
        new(Optional<Scores404ErrorRetrieveAScore>.Some(value), default);

    private static RetrieveAScoreError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetScores404ErrorRetrieveAScore([NotNullWhen(true)] out Scores404ErrorRetrieveAScore? value) =>
        _scores404ErrorRetrieveAScoreValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Scores404ErrorRetrieveAScore, TResult> onScores404ErrorRetrieveAScore,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetScores404ErrorRetrieveAScore(
                out var scores404ErrorRetrieveAScoreValue) => onScores404ErrorRetrieveAScore(
                scores404ErrorRetrieveAScoreValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAScoreError)} holds no value.")
        };

    public void Match(Action<Scores404ErrorRetrieveAScore> onScores404ErrorRetrieveAScore, Action<RawError> otherwise)
    {
        if (TryGetScores404ErrorRetrieveAScore(
            out var scores404ErrorRetrieveAScoreValue)) onScores404ErrorRetrieveAScore(
            scores404ErrorRetrieveAScoreValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAScoreError)} holds no value.");
    }

    private static Task<RetrieveAScoreError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Scores404ErrorRetrieveAScore>().As(AsScores404ErrorRetrieveAScore),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAScoreError> Response { get; } = new(Create);
}
