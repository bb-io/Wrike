namespace Apps.Wrike.Models.Responses;

public class TaskEventResponse
{
    [Display("Task ID")]
    public string TaskId { get; set; } = string.Empty;

    [Display("Webhook ID")]
    public string WebhookId { get; set; } = string.Empty;

    [Display("Event type")]
    public string EventType { get; set; } = string.Empty;

    [Display("Event author ID")]
    public string EventAuthorId { get; set; } = string.Empty;

    [Display("Last updated date")]
    public DateTime? LastUpdatedDate { get; set; }

    [Display("Status")]
    public string? Status { get; set; }

    [Display("Old status")]
    public string? OldStatus { get; set; }

    [Display("Custom status ID")]
    public string? CustomStatusId { get; set; }

    [Display("Old custom status ID")]
    public string? OldCustomStatusId { get; set; }

    [Display("Custom field ID")]
    public string? CustomFieldId { get; set; }

    [Display("Value")]
    public string? Value { get; set; }

    [Display("Old value")]
    public string? OldValue { get; set; }

    [Display("Delivery ID")]
    public string? DeliveryId { get; set; }
}
