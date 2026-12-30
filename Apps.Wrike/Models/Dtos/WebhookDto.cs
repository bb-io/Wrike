namespace Apps.Wrike.Models.Dtos;

public class WebhookDto
{
    [JsonProperty("id")]
    public string WebhookId { get; set; } = string.Empty;

    [JsonProperty("hookUrl")]
    public string HookUrl { get; set; } = string.Empty;

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;
}
