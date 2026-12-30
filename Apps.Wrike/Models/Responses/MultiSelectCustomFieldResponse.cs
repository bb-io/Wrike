namespace Apps.Wrike.Models.Responses;

public class MultiSelectCustomFieldResponse
{
    [Display("Custom field ID")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Selected values")]
    public List<string> SelectedValues { get; set; } = [];
}
