using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.Scores;

namespace Activecampaign.Api;

public sealed class Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Scores(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign List All Scores
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScoresResponseListAllScores"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ScoresResponseListAllScores> ListAllScores(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scores"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScoresResponseListAllScores>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Score
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScoresResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveAScoreError"/> when the server returns an error response.</exception>
    public Task<ScoresResponse> RetrieveAScore(RetrieveAScoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scores/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScoresResponse>(),
            RetrieveAScoreError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
