namespace Apps.Wrike.Models.Responses;

public class ContactResponse
{
    [Display("User ID")]
    public string UserId { get; set; } = string.Empty;

    [Display("First name")]
    public string FirstName { get; set; } = string.Empty;

    [Display("Last name")]
    public string LastName { get; set; } = string.Empty;

    [Display("Primary email")]
    public string? PrimaryEmail { get; set; }

    [Display("Type")]
    public string Type { get; set; } = string.Empty;
}
