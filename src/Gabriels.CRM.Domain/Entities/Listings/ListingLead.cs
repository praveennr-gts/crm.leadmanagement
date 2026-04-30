using Gabriels.CRM.Domain.Entities.Account;

namespace Gabriels.CRM.Domain.Entities.Listings;

public class ListingLead
{
    public Website? Website { get; set; }
    public int IdContact { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int IdContactStatus { get; set; }
    public int IdLeadType { get; set; }
    public string InquiryDate { get; set; } = string.Empty;
    public string InquiryMessage { get; set; } = string.Empty;
    public string RequestDateTime { get; set; } = string.Empty;
    public string? ReferrerURL { get; set; }
}
