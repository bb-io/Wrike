namespace Apps.Wrike.Models.Responses;

public class CustomFieldResponse
{
    [Display("Custom field ID")]
    [JsonProperty("id")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Title")]
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [Display("Type")]
    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [Display("Archived")]
    [JsonProperty("archived")]
    public bool Archived { get; set; }

    [Display("Settings")]
    [JsonProperty("settings")]
    public FieldSettingsResponse? Settings { get; set; }

    internal bool Matches(FieldKind kind, bool writable)
    {
        if (Archived || (writable && (Settings?.ReadOnly == true || Type is "CalculatedNumeric" or "CalculatedDate")))
            return false;

        return kind switch
        {
            FieldKind.Text => Type == "Text",
            FieldKind.Number => Type is "Numeric" or "Currency" or "Percentage" or "CalculatedNumeric",
            FieldKind.Date => Type is "Date" or "CalculatedDate",
            FieldKind.Checkbox => Type == "Checkbox",
            FieldKind.SingleSelect => Type == "DropDown",
            FieldKind.MultiSelect => Type == "Multiple",
            FieldKind.People => Type == "Contacts",
            _ => kind == FieldKind.Any
        };
    }
}
