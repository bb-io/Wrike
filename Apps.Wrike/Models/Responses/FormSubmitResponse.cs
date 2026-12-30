namespace Apps.Wrike.Models.Responses;

public class FormSubmitResponse
{
    [Display("Request form ID")]
    public string RequestFormId { get; set; } = string.Empty;

    [Display("Task ID")]
    public string? TaskId { get; set; }

    [Display("Project ID")]
    public string? ProjectId { get; set; }
}
