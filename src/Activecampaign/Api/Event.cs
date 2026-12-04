using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.Event;

namespace Activecampaign.Api;

public sealed class Event
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Event(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Track event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TrackEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Track an event using event tracking. Event Tracking must be toggled on in your ActiveCampaign account on "Website" -&gt; "Site Tracking" (scroll down to Event tracking) in order for this call to work.
    /// </remarks>
    public Task<EventResponse> TrackEvent(TrackEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultTrackcmpEventApi("/event"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EventResponse>(),
            TrackEventError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
