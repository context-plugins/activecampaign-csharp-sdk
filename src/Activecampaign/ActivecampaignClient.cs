using System.Net.Http;
using Activecampaign.Api;
using Activecampaign.Core;
using Activecampaign.Core.Configuration;
using Activecampaign.Core.Logging;
using Activecampaign.Core.Models;

namespace Activecampaign;

/// <summary>
/// The primary REST API for ActiveCampaign, organized around resources such as contacts, deals, accounts, automations, campaigns, messages, lists, tags, webhooks, custom objects, and ecommerce entities.
/// </summary>
public sealed class ActivecampaignClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public ActivecampaignClient(HttpClient httpClient, ActivecampaignClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "ActivecampaignClient/3 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "3"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ACTIVECAMPAIGN_LOG"),
            "ActivecampaignClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Ai Ai => field ??= new Ai(_rawClient, _server, _auth);

    /// <summary>
    /// Manage documents attached to AI customization profiles.
    /// </summary>
    public AiCustomizationDocuments AiCustomizationDocuments =>
        field ??= new AiCustomizationDocuments(_rawClient, _server, _auth);

    /// <summary>
    /// Manage custom instructions for AI customization profiles.
    /// </summary>
    public AiCustomizationInstructions AiCustomizationInstructions =>
        field ??= new AiCustomizationInstructions(_rawClient, _server, _auth);

    /// <summary>
    /// Manage AI customization profiles.
    /// </summary>
    public AiCustomizationProfiles AiCustomizationProfiles =>
        field ??= new AiCustomizationProfiles(_rawClient, _server, _auth);

    public Accounts Accounts => field ??= new Accounts(_rawClient, _server, _auth);

    public Addresses Addresses => field ??= new Addresses(_rawClient, _server, _auth);

    public Automations Automations => field ??= new Automations(_rawClient, _server, _auth);

    public BrandingApi BrandingApi => field ??= new BrandingApi(_rawClient, _server, _auth);

    public Broadcasts Broadcasts => field ??= new Broadcasts(_rawClient, _server, _auth);

    public BulkImport BulkImport => field ??= new BulkImport(_rawClient, _server, _auth);

    /// <summary>
    /// Read-only CRM pipeline reporting and metrics.
    /// </summary>
    public CrmReporting CrmReporting => field ??= new CrmReporting(_rawClient, _server, _auth);

    /// <summary>
    /// Configure CRM synchronization for HQ pipelines.
    /// </summary>
    public CrmSync CrmSync => field ??= new CrmSync(_rawClient, _server, _auth);

    /// <summary>
    /// Manage CRM synchronization settings.
    /// </summary>
    public CrmSyncSettings CrmSyncSettings => field ??= new CrmSyncSettings(_rawClient, _server, _auth);

    public Calendars Calendars => field ??= new Calendars(_rawClient, _server, _auth);

    public Campaigns Campaigns => field ??= new Campaigns(_rawClient, _server, _auth);

    /// <summary>
    /// Create and manage snapshots of reseller child accounts.
    /// </summary>
    public ChildAccountSnapshots ChildAccountSnapshots =>
        field ??= new ChildAccountSnapshots(_rawClient, _server, _auth);

    /// <summary>
    /// Manage reseller child accounts.
    /// </summary>
    public ChildAccounts ChildAccounts => field ??= new ChildAccounts(_rawClient, _server, _auth);

    public Contacts Contacts => field ??= new Contacts(_rawClient, _server, _auth);

    public Conversations Conversations => field ??= new Conversations(_rawClient, _server, _auth);

    public CountHistory CountHistory => field ??= new CountHistory(_rawClient, _server);

    public Credits Credits => field ??= new Credits(_rawClient, _server, _auth);

    public CustomObjects CustomObjects => field ??= new CustomObjects(_rawClient, _server, _auth);

    public Deals Deals => field ??= new Deals(_rawClient, _server, _auth);

    public Ecommerce Ecommerce => field ??= new Ecommerce(_rawClient, _server, _auth);

    public Event Event => field ??= new Event(_rawClient, _server);

    public EventTrackingApi EventTrackingApi => field ??= new EventTrackingApi(_rawClient, _server, _auth);

    public Failures Failures => field ??= new Failures(_rawClient, _server, _auth);

    public Fields Fields => field ??= new Fields(_rawClient, _server, _auth);

    /// <summary>
    /// Storage quota information for the partner.
    /// </summary>
    public Files Files => field ??= new Files(_rawClient, _server, _auth);

    public Flows Flows => field ??= new Flows(_rawClient, _server, _auth);

    public Forms Forms => field ??= new Forms(_rawClient, _server, _auth);

    public Groups Groups => field ??= new Groups(_rawClient, _server, _auth);

    /// <summary>
    /// Retrieve and update partner insight cards.
    /// </summary>
    public InsightCards InsightCards => field ??= new InsightCards(_rawClient, _server, _auth);

    public Lists Lists => field ??= new Lists(_rawClient, _server, _auth);

    /// <summary>
    /// Supported language and timezone catalogs.
    /// </summary>
    public Locales Locales => field ??= new Locales(_rawClient, _server, _auth);

    /// <summary>
    /// Return all Contact id's that match the given Segment and provided Additional Criteria
    /// </summary>
    public MatchAll MatchAll => field ??= new MatchAll(_rawClient, _server);

    /// <summary>
    /// Evaluate Contact Id against the provided SegmentId. Returns <c>true</c> if Contact matches the given Segment
    /// </summary>
    public MatchOne MatchOne => field ??= new MatchOne(_rawClient, _server, _auth);

    public Messages Messages => field ??= new Messages(_rawClient, _server, _auth);

    public Metrics Metrics => field ??= new Metrics(_rawClient, _server, _auth);

    public MostRecentCountHistory MostRecentCountHistory => field ??= new MostRecentCountHistory(_rawClient, _server);

    public Notes Notes => field ??= new Notes(_rawClient, _server, _auth);

    public Other Other => field ??= new Other(_rawClient, _server, _auth);

    public Personalizations Personalizations => field ??= new Personalizations(_rawClient, _server, _auth);

    public Recipients Recipients => field ??= new Recipients(_rawClient, _server, _auth);

    public SavedResponses SavedResponses => field ??= new SavedResponses(_rawClient, _server, _auth);

    /// <summary>
    /// Saved Segments have a name and are visible on the app/segments page. Saved Segments have Summaries
    /// </summary>
    public SavedSegmentSummaries SavedSegmentSummaries =>
        field ??= new SavedSegmentSummaries(_rawClient, _server, _auth);

    public Scores Scores => field ??= new Scores(_rawClient, _server, _auth);

    /// <summary>
    /// Segment JSON structure is extremely flexible. Only segments that are supported by the segment-builder are guaranteed to work as expected. Specific Conditions types only support a subset of FieldDO and AggregateDO options. Please refer to your account's /app/segments/segment-builder page to verify what Segment JSON configurations are possible.
    /// </summary>
    public Segments Segments => field ??= new Segments(_rawClient, _server, _auth);

    public SiteTrackingApi SiteTrackingApi => field ??= new SiteTrackingApi(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server, _auth);

    public TemplateApi TemplateApi => field ??= new TemplateApi(_rawClient, _server);

    public Templates Templates => field ??= new Templates(_rawClient, _server, _auth);

    public Users Users => field ??= new Users(_rawClient, _server, _auth);

    public WebhooksApi WebhooksApi => field ??= new WebhooksApi(_rawClient, _server, _auth);
}
