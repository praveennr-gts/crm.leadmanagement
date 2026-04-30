namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactValidator
{
    public IEnumerable<FieldValidator> FieldValidators { get; set; } = [];
}
