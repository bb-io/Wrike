namespace Apps.Wrike.Models.Requests;

public class UpdateDateCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdateDateCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value", Description = "Enter a date or a date and time in UTC.")]
    public DateTime Value { get; set; }
}
