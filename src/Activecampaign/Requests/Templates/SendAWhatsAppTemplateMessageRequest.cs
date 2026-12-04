using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Activecampaign.Requests.Templates;

/// <summary>
/// The inputs of the SendAWhatsAppTemplateMessage operation.
/// </summary>
public sealed record SendAWhatsAppTemplateMessageRequest
{
    /// <summary>
    /// Template Id
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The phone number to send the WhatsApp Template to.
    /// </summary>
    [MaxLength(20)]
    public required string Phone { get; init; }

    /// <summary>
    /// An array of variables to be used in the WhatsApp Template. Variables are taken in order HEADER, BODY and BUTTONs. (e.g. position 0 corresponds to the HEADER (if it exists) or variable {{1}}, position 1 to variable {{2}} and so on.
    /// </summary>
    public IReadOnlyList<string>? Variables { get; init; }
}
