namespace Apps.Wrike.Models.Requests;

public class GetTextCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetTextCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
