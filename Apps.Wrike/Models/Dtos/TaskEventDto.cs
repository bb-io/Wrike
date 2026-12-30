namespace Apps.Wrike.Models.Dtos;

internal class TaskEventDto
{
    [JsonProperty("fields")]
    internal TaskEventFieldsDto? Fields { get; set; }

    [JsonProperty("taskId")]
    public string TaskId { get; set; } = string.Empty;

    [JsonProperty("webhookId")]
    public string WebhookId { get; set; } = string.Empty;

    [JsonProperty("eventType")]
    public string EventType { get; set; } = string.Empty;

    [JsonProperty("eventAuthorId")]
    public string EventAuthorId { get; set; } = string.Empty;

    [JsonProperty("lastUpdatedDate")]
    public DateTime? LastUpdatedDate { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("oldStatus")]
    public string? OldStatus { get; set; }

    [JsonProperty("customStatusId")]
    public string? CustomStatusId { get; set; }

    [JsonProperty("oldCustomStatusId")]
    public string? OldCustomStatusId { get; set; }

    [JsonProperty("customFieldId")]
    public string? CustomFieldId { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("oldValue")]
    public string? OldValue { get; set; }
}

internal class TaskEventFieldsDto
{
    [JsonProperty("customFields")]
    public List<FieldValueDto>? CustomFields { get; set; }
}
