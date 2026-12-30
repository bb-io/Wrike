namespace Apps.Wrike.Models.Requests;

public class UpdateMultiSelectCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdateMultiSelectCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Values")]
    [DataSource(typeof(FieldOptionHandler))]
    public List<string> Values { get; set; } = [];

    [Display("Add on update", Description = "Keep existing selections and add new ones. By default, replace all selections.")]
    public bool? AddOnUpdate { get; set; }
}
