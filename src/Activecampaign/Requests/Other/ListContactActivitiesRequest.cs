using System;

namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the ListContactActivities operation.
/// </summary>
public sealed record ListContactActivitiesRequest
{
    /// <summary>
    /// Required Contact ID
    /// </summary>
    public int? Contact { get; init; }

    /// <summary>
    /// Filter for activities after a specific DateTime
    /// </summary>
    public DateTimeOffset? After { get; init; }

    /// <summary>
    /// Activities to include: notes, notes.user, recipients, recipients.recipient, reference, reference.automation, reference.campaign, reference.campaign.campaignList, reference.campaign.campaignMessage, reference.campaignMessage, reference.contact, reference.contactList, reference.contactList.list, reference.deal, reference.deal.contact, reference.dealTasktype, reference.link, reference.list, reference.log, reference.log.campaign, reference.log.contact, reference.log.message, reference.message, reference.note, reference.sms, reference.sms.automation, user
    /// </summary>
    public string Include { get; init; } = "activities to include";

    /// <summary>
    /// Order activities by tstamp
    /// </summary>
    public string? OrdersTstamp { get; init; }

    /// <summary>
    /// FALSE: Excludes email data fields under each activity. No specific connection to emails is mentioned in the JSON data.​ TRUE: Returns deal activities that include email data fields like "connection_email." Each deal activity specifies the addition of email connection information along with timestamps and relevant metadata.
    /// </summary>
    public bool Emails { get; init; } = false;
}
