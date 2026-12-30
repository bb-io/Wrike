namespace Apps.Wrike.Models.Requests;

public class UpdateNumberCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdateNumberCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public double Value { get; set; }
}
