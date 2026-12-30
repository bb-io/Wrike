namespace Apps.Wrike.Models.Responses;

public class MetadataResponse
{
    [Display("Key")]
    public string Key { get; set; } = string.Empty;

    [Display("Value")]
    public string? Value { get; set; }
}
