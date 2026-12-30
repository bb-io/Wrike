namespace Apps.Wrike.Models.Requests;

public class ClearTaskCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(ClearTaskCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
