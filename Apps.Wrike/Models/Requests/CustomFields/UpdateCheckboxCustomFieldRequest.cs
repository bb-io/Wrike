namespace Apps.Wrike.Models.Requests;

public class UpdateCheckboxCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdateCheckboxCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public bool Value { get; set; }
}
