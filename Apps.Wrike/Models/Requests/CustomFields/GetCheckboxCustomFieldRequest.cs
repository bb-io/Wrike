namespace Apps.Wrike.Models.Requests;

public class GetCheckboxCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetCheckboxCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
