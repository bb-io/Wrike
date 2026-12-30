namespace Apps.Wrike.Models.Responses;

public class NumberCustomFieldResponse
{
    [Display("Custom field ID")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public double? Value { get; set; }
}
