namespace Apps.Wrike.Handlers;

public class UpdateSingleSelectCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.SingleSelect;
    private protected override bool Writable => true;
}
