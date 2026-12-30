namespace Apps.Wrike.Models.Responses;

public class StatusResponse
{
    [Display("Custom status ID")]
    public string CustomStatusId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Group")]
    public string Group { get; set; } = string.Empty;

    [Display("Hidden")]
    public bool Hidden { get; set; }
}
