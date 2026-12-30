namespace Apps.Wrike.Models.Dtos;

internal class WorkflowDto
{
    [JsonProperty("id")]
    public string WorkflowId { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("customStatuses")]
    public List<StatusDto> CustomStatuses { get; set; } = [];
}
