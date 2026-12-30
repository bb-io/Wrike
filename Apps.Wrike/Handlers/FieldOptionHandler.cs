namespace Apps.Wrike.Handlers;

public class FieldOptionHandler(InvocationContext invocationContext, [ActionParameter] CustomFieldIdentifier parent) : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(parent.CustomFieldId))
            return [];

        var fields = await Client.ExecuteWithErrorHandling<Envelope<CustomFieldResponse>>(new RestRequest($"customfields/{InputValidator.Id(parent.CustomFieldId, "Custom field ID")}"));
        var field = fields.Data.FirstOrDefault(x => x.CustomFieldId == parent.CustomFieldId);
        if (field?.Type is not ("DropDown" or "Multiple") || field.Settings == null || field.Archived)
            return [];

        return GetOptions(field.Settings, context.SearchString);
    }

    internal static IEnumerable<DataSourceItem> GetOptions(FieldSettingsResponse settings, string? search)
    {
        return settings.Choices()
            .Where(x => string.IsNullOrWhiteSpace(search) || x.Contains(search, StringComparison.OrdinalIgnoreCase))
            .Take(20)
            .Select(x => new DataSourceItem(x, x));
    }
}
