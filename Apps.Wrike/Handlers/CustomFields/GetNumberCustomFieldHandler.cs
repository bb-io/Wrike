namespace Apps.Wrike.Handlers;

public class GetNumberCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.Number;
}
