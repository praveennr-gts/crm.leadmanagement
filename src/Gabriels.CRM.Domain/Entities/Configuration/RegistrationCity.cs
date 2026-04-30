namespace Gabriels.CRM.Domain.Entities.Configuration;

public class RegistrationCity
{
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public int IdCity { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public bool IdMLSEnabled { get; set; }
    public bool EmailEnabled { get; set; }
}
