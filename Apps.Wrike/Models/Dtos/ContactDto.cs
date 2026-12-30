namespace Apps.Wrike.Models.Dtos;

internal class ContactDto
{
    [JsonProperty("id")]
    public string UserId { get; set; } = string.Empty;

    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonProperty("primaryEmail")]
    public string? PrimaryEmail { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;
}
