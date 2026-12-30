namespace Apps.Wrike.Models.Responses;

public class CheckboxCustomFieldResponse
{
    [Display("Custom field ID")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public bool? Value { get; set; }
}
