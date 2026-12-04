using Activecampaign.Models;

namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the CreateATaskReminder operation.
/// </summary>
public sealed record CreateATaskReminderRequest
{
    public TaskNotificationsRequest? Body { get; init; }
}
