namespace Apps.Wrike.Handlers;

public class GetMultiSelectCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.MultiSelect;
}
