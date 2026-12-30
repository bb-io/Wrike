namespace Apps.Wrike.Handlers;

public class UpdateTextCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.Text;
    private protected override bool Writable => true;
}
