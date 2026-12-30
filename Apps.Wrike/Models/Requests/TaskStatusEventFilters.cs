namespace Apps.Wrike.Models.Requests;

public class TaskStatusEventFilters
{
    [Display("Space ID", Description = "Select a space to narrow discovery. Mapped IDs are accepted.")]
    [DataSource(typeof(SpaceHandler))]
    public string? SpaceId { get; set; }

    [Display("Workflow ID", Description = "Select a workflow to choose a target status.")]
    [DataSource(typeof(WorkflowHandler))]
    public string? WorkflowId { get; set; }

    [Display("Target status ID", Description = "Only start a flight when the task moves to this status.")]
    [DataSource(typeof(StatusHandler))]
    public string? TargetStatusId { get; set; }

    [Display("Custom field ID")]
    [DataSource(typeof(CustomFieldHandler))]
    public string? CustomFieldId { get; set; }

    [Display("Custom field value", Description = "Enter the full text or one selected option name. Matching ignores case. Set together with Custom field ID.")]
    public string? CustomFieldValue { get; set; }
}
