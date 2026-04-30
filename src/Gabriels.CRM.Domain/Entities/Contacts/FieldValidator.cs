namespace Gabriels.CRM.Domain.Entities.Contacts;

public class FieldValidator
{
    public string FieldName { get; set; } = string.Empty;
    public Validator Validator { get; set; } = new();
}
