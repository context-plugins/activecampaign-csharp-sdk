using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Models.AnyOf;
using Activecampaign.Requests.TemplateApi;

namespace Activecampaign.Api;

public sealed class TemplateApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal TemplateApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create Shareable Campaign Template Link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TemplateShareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a shareable link to a campaign template
    /// </remarks>
    public Task<TemplateShareResponse> CreateShareableCampaignTemplateLink(CreateShareableCampaignTemplateLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultV2TemplateApi("/template/share"),
            [],
            [new Param("api_key", request.ApiKey), new Param("id", request.Id)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateShareResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
