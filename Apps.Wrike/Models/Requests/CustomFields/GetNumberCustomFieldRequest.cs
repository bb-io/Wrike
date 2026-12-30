namespace Apps.Wrike.Models.Requests;

public class GetNumberCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetNumberCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
