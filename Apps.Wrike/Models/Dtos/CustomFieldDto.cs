namespace Apps.Wrike.Models.Dtos;

internal class CustomFieldDto
{
    [JsonProperty("id")]
    public string CustomFieldId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("archived")]
    public bool Archived { get; set; }

    [JsonProperty("settings")]
    public FieldSettingsDto? Settings { get; set; }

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
