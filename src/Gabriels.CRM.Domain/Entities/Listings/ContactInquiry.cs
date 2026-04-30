using Gabriels.CRM.Domain.Enums;

namespace Gabriels.CRM.Domain.Entities.Listings;

public class ContactInquiry
{
    public string IdRecord { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string DisplayTitle { get; set; } = string.Empty;
    public RecordType RecordType { get; set; }
    public string? ReferrerUrl { get; set; }
    public string? Message { get; set; }
    public string? SEOUrl { get; set; }
    public string Channel { get; set; } = string.Empty;
    public string? PropertyThumbnail { get; set; }
    public string DateCreated { get; set; } = string.Empty;
    public int IdLogMPSEmail { get; set; }
    public int IdLeadRecordAssociation { get; set; }
    public int IdEntryType { get; set; }
}
