namespace Apps.Wrike.Models.Responses;

public class TaskDatesResponse
{
    [Display("Type")]
    public string Type { get; set; } = string.Empty;

    [Display("Start")]
    public DateTime? Start { get; set; }

    [Display("Due")]
    public DateTime? Due { get; set; }

    [Display("Duration")]
    public int? Duration { get; set; }
}
