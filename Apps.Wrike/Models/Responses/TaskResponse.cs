namespace Apps.Wrike.Models.Responses;

public class TaskResponse
{
    [Display("Task ID")]
    public string TaskId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Status")]
    public string Status { get; set; } = string.Empty;

    [Display("Custom status ID")]
    public string? CustomStatusId { get; set; }

    [Display("Permalink")]
    public string Permalink { get; set; } = string.Empty;

    [Display("Parent IDs")]
    public List<string> ParentIds { get; set; } = [];

    [Display("Super task IDs")]
    public List<string> SuperTaskIds { get; set; } = [];

    [Display("Sub task IDs")]
    public List<string> SubTaskIds { get; set; } = [];

    [Display("Responsible IDs")]
    public List<string> ResponsibleIds { get; set; } = [];

    [Display("Custom fields")]
    public List<FieldValueResponse> CustomFields { get; set; } = [];

    [Display("Metadata")]
    public List<MetadataResponse> Metadata { get; set; } = [];

    [Display("Dates")]
    public TaskDatesResponse? Dates { get; set; }

    [Display("Created date")]
    public DateTime? CreatedDate { get; set; }

    [Display("Updated date")]
    public DateTime? UpdatedDate { get; set; }
}
