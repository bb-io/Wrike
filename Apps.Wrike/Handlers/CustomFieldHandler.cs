namespace Apps.Wrike.Handlers;

public class CustomFieldHandler(InvocationContext invocationContext, [ActionParameter] SpaceIdentifier parent) : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private protected virtual FieldKind Kind => FieldKind.Any;
    private protected virtual bool Writable => false;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var path = string.IsNullOrWhiteSpace(parent.SpaceId)
            ? "customfields"
            : $"spaces/{InputValidator.Id(parent.SpaceId, "Space ID")}/customfields";
        var items = await Client.Paginate<CustomFieldDto>(() => new RestRequest(path), failOnLimit: true);
        return items.Where(x => x.Matches(Kind, Writable))
            .Select(x => new DataSourceItem(x.CustomFieldId, $"{x.Title} · {x.Type}"))
            .Where(x => string.IsNullOrWhiteSpace(context.SearchString) || x.DisplayName.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase) || x.Value.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase))
            .DistinctBy(x => x.Value)
            .Take(20);
    }
}
