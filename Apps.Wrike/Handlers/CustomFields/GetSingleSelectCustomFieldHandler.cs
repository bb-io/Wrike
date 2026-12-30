namespace Apps.Wrike.Handlers;

public class GetSingleSelectCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.SingleSelect;
}
