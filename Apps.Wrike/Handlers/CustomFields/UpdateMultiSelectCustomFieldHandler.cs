namespace Apps.Wrike.Handlers;

public class UpdateMultiSelectCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.MultiSelect;
    private protected override bool Writable => true;
}
