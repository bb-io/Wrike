namespace Apps.Wrike.Handlers;

public class GetCheckboxCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.Checkbox;
}
