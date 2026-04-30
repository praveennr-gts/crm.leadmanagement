namespace Gabriels.CRM.Domain.Entities.Campaigns;

public class QueueDripEmailPending
{
    public int IdDripEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
