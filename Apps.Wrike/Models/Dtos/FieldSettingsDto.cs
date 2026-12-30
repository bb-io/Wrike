namespace Apps.Wrike.Models.Dtos;

internal class FieldSettingsDto
{
    [JsonProperty("readOnly")]
    public bool ReadOnly { get; set; }

    [JsonProperty("values")]
    public List<string> Values { get; set; } = [];

    [JsonProperty("options")]
    public List<FieldOptionDto> Options { get; set; } = [];

    [JsonProperty("allowOtherValues")]
    public bool AllowOtherValues { get; set; }

    [JsonProperty("allowTime")]
    public bool AllowTime { get; set; }

    internal IEnumerable<string> Choices() =>
        (Values ?? []).Concat((Options ?? []).Select(x => x.Value))
            .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal);
}
