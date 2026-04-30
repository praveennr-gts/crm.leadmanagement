namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class ColorPreset
{
    public string Colors { get; set; } = string.Empty;
    public int IdCollection { get; set; }
    public int IdHeaderStyle { get; set; }
    public bool TopPick { get; set; }
}
