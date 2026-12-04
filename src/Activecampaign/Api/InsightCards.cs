using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.InsightCards;

namespace Activecampaign.Api;

/// <summary>
/// Retrieve and update partner insight cards.
/// </summary>
public sealed class InsightCards
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal InsightCards(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get a list of the latest insight cards
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="InsightCardResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInsightCardsGetListLatestError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<InsightCardResponse>> GetInsightCardsGetListLatest(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/insight-cards/v1/insights"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<InsightCardResponse>>(),
            GetInsightCardsGetListLatestError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update insight card state
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InsightCardResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchInsightCardsUpdateStateError"/> when the server returns an error response.</exception>
    public Task<InsightCardResponse> PatchInsightCardsUpdateState(PatchInsightCardsUpdateStateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/insight-cards/v1/insights/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InsightCardResponse>(),
            PatchInsightCardsUpdateStateError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);
}
