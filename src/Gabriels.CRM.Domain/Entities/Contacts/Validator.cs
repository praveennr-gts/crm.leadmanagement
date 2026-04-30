namespace Gabriels.CRM.Domain.Entities.Contacts;

public class Validator
{
    public bool IsRequired { get; set; }
    public string RegExp { get; set; } = string.Empty;
    public string RegExpMessage { get; set; } = string.Empty;
}
