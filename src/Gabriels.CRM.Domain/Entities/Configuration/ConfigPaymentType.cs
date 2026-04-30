namespace Gabriels.CRM.Domain.Entities.Configuration;

public class ConfigPaymentType
{
    public int IdPaymentType { get; set; }
    public string PackageType { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public double Cost { get; set; }
}
