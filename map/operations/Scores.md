<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scores — operations

Accessor: `client.Scores` · Source: `src/Activecampaign/Api/Scores.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAllScores

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllScores(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScoresResponseListAllScores`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ScoresResponseListAllScores` | `src/Activecampaign/Models/ScoresResponseListAllScores.cs` |

### RetrieveAScore

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAScore(RetrieveAScoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ScoresResponse`
- **Error**: `ApiException<RetrieveAScoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetScores404ErrorRetrieveAScore([NotNullWhen(true)] out Scores404ErrorRetrieveAScore? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAScoreRequest` | `src/Activecampaign/Requests/Scores/RetrieveAScoreRequest.cs` |
| `ScoresResponse` | `src/Activecampaign/Models/ScoresResponse.cs` |
| `RetrieveAScoreError` | `src/Activecampaign/Errors/RetrieveAScoreError.cs` |
| `Scores404ErrorRetrieveAScore` | `src/Activecampaign/Models/Scores404ErrorRetrieveAScore.cs` |

