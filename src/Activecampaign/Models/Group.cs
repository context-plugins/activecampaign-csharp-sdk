using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Group
{
    /// <summary>
    /// Title of the group to be created
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Group description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("descript")]
    public string? Descript { get; init; }

    /// <summary>
    /// Permission for adding messages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgMessageAdd")]
    public bool? PgMessageAdd { get; init; } = false;

    /// <summary>
    /// Whether or not to force unsubscribe links
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscribelink")]
    public bool? Unsubscribelink { get; init; } = false;

    /// <summary>
    /// Whether or not to force optin confirm for this group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optinconfirm")]
    public bool? Optinconfirm { get; init; } = false;

    /// <summary>
    /// Permission for adding lists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgListAdd")]
    public bool? PgListAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing lists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgListEdit")]
    public bool? PgListEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting lists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgListDelete")]
    public bool? PgListDelete { get; init; } = false;

    /// <summary>
    /// Permission for managing custom email headers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgListHeaders")]
    public bool? PgListHeaders { get; init; } = false;

    /// <summary>
    /// Permission for managing Unsubscribe By Email
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgListEmailaccount")]
    public bool? PgListEmailaccount { get; init; } = false;

    /// <summary>
    /// Permission for accessing list bounce settings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgListBounce")]
    public bool? PgListBounce { get; init; } = false;

    /// <summary>
    /// Permission for editing messages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgMessageEdit")]
    public bool? PgMessageEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting messages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgMessageDelete")]
    public bool? PgMessageDelete { get; init; } = false;

    /// <summary>
    /// Permission for sending messages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgMessageSend")]
    public bool? PgMessageSend { get; init; } = false;

    /// <summary>
    /// Permission for adding contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactAdd")]
    public bool? PgContactAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactEdit")]
    public bool? PgContactEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactDelete")]
    public bool? PgContactDelete { get; init; } = false;

    /// <summary>
    /// Permission for merging contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactMerge")]
    public bool? PgContactMerge { get; init; } = false;

    /// <summary>
    /// Permission for importing contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactImport")]
    public bool? PgContactImport { get; init; } = false;

    /// <summary>
    /// Permission for approving contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactApprove")]
    public bool? PgContactApprove { get; init; } = false;

    /// <summary>
    /// Permission for exporting contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactExport")]
    public bool? PgContactExport { get; init; } = false;

    /// <summary>
    /// Permission for syncing contacts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactSync")]
    public bool? PgContactSync { get; init; } = false;

    /// <summary>
    /// Permission for managing contact list segments
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactFilters")]
    public bool? PgContactFilters { get; init; } = false;

    /// <summary>
    /// Permission for managing contact actions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactActions")]
    public bool? PgContactActions { get; init; } = false;

    /// <summary>
    /// Permission for managing contact custom fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgContactFields")]
    public bool? PgContactFields { get; init; } = false;

    /// <summary>
    /// Permission for adding users
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pg_user_add")]
    public bool? PgUserAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing users
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pg_user_edit")]
    public bool? PgUserEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting users
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pg_user_delete")]
    public bool? PgUserDelete { get; init; } = false;

    /// <summary>
    /// Permission for adding groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgGroupAdd")]
    public bool? PgGroupAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgGroupEdit")]
    public bool? PgGroupEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgGroupDelete")]
    public bool? PgGroupDelete { get; init; } = false;

    /// <summary>
    /// Permission for adding templates
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgTemplateAdd")]
    public bool? PgTemplateAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing templates
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgTemplateEdit")]
    public bool? PgTemplateEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting templates
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgTemplateDelete")]
    public bool? PgTemplateDelete { get; init; } = false;

    /// <summary>
    /// Permission for adding personalization tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgPersonalizationAdd")]
    public bool? PgPersonalizationAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing personalization tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgPersonalizationEdit")]
    public bool? PgPersonalizationEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting personalization tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgPersonalizationDelete")]
    public bool? PgPersonalizationDelete { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgAutomationManage")]
    public bool? PgAutomationManage { get; init; } = false;

    /// <summary>
    /// Permission for editing subscription forms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgFormEdit")]
    public bool? PgFormEdit { get; init; } = false;

    /// <summary>
    /// Permission for viewing campaign reports
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgReportsCampaign")]
    public bool? PgReportsCampaign { get; init; } = false;

    /// <summary>
    /// Permission for viewing list reports
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgReportsList")]
    public bool? PgReportsList { get; init; } = false;

    /// <summary>
    /// Permission for viewing user reports
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgReportsUser")]
    public bool? PgReportsUser { get; init; } = false;

    /// <summary>
    /// Campaign ID of last campaign report viewed to decide whether to show link on startup
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgStartupReports")]
    public bool? PgStartupReports { get; init; } = false;

    /// <summary>
    /// Permission for viewing trend reports
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgReportsTrend")]
    public bool? PgReportsTrend { get; init; } = false;

    /// <summary>
    /// Whether or not to show the "getting started" tutorial on overview page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgStartupGettingstarted")]
    public bool? PgStartupGettingstarted { get; init; } = false;

    /// <summary>
    /// Permission for viewing deals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgDeal")]
    public bool? PgDeal { get; init; } = false;

    /// <summary>
    /// Permission for deleting deals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgDealDelete")]
    public bool? PgDealDelete { get; init; } = false;

    /// <summary>
    /// Permission for reassigning deals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgDealReassign")]
    public bool? PgDealReassign { get; init; } = false;

    /// <summary>
    /// Permission for adding deal groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgDealGroupAdd")]
    public bool? PgDealGroupAdd { get; init; } = false;

    /// <summary>
    /// Permission for editing deal groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgDealGroupEdit")]
    public bool? PgDealGroupEdit { get; init; } = false;

    /// <summary>
    /// Permission for deleting deals groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgDealGroupDelete")]
    public bool? PgDealGroupDelete { get; init; } = false;

    /// <summary>
    /// Permission for managing saved responses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgSavedResponsesManage")]
    public bool? PgSavedResponsesManage { get; init; } = false;

    /// <summary>
    /// Permission for managing tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgTagManage")]
    public bool? PgTagManage { get; init; } = false;

    /// <summary>
    /// Whether or not this group requires all campaigns to be approved
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reqApproval")]
    public bool? ReqApproval { get; init; } = false;

    /// <summary>
    /// Whether or not this group requires first campaign to be approved
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reqApproval1st")]
    public bool? ReqApproval1St { get; init; } = false;

    /// <summary>
    /// Who to notify for approval related issues (email)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reqApprovalNotify")]
    public string? ReqApprovalNotify { get; init; }

    /// <summary>
    /// Whether or not to show social links in campaigns sent from this group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("socialdata")]
    public bool? Socialdata { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
