namespace Apps.Wrike.Models.Responses;

public class FormItemResponse
{
    [Display("Item ID")]
    public string ItemId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;
}
