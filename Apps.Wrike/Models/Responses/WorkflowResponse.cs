namespace Apps.Wrike.Models.Responses;

public class WorkflowResponse
{
    [Display("Workflow ID")]
    public string WorkflowId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Custom statuses")]
    public List<StatusResponse> CustomStatuses { get; set; } = [];
}
