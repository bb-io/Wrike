namespace Apps.Wrike.Handlers;

public class UpdateCheckboxCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.Checkbox;
    private protected override bool Writable => true;
}
