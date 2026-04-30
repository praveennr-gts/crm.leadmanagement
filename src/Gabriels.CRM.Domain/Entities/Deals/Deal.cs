using Gabriels.CRM.Domain.Entities.Contacts;

namespace Gabriels.CRM.Domain.Entities.Deals;

public class Deal
{
    public int IdDeal { get; set; }
    public int? IdLead { get; set; }
    public int IdContact { get; set; }
    public int IdAccount { get; set; }
    public int IdAccountGroup { get; set; }
    public string LeadName { get; set; } = string.Empty;
    public Contact? LeadContactData { get; set; }
    public double ListingPrice { get; set; }
    public string? DisplayAddress { get; set; }
    public string? IdListing { get; set; }
    public string? MLSId { get; set; }
    public double ContractPrice { get; set; }
    public string? StartDate { get; set; }
    public string? ClosingDate { get; set; }
    public int IdDealSide { get; set; }
    public string DealSide { get; set; } = string.Empty;
    public string? IdsAgentBuy { get; set; }
    public string? NamesAgentBuy { get; set; }
    public string? IdsAgentList { get; set; }
    public string? NamesAgentList { get; set; }
    public double CommissionBuy { get; set; }
    public double CommissionList { get; set; }
    public string DateCreated { get; set; } = string.Empty;
    public string? PaidDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? Channel { get; set; }
    public string? PropertyThumbnail { get; set; }
    public string? SeoURL { get; set; }
    public int IdDealStatus { get; set; }
    public int IdDealType { get; set; }
    public double? ReferralAmount { get; set; }
    public decimal? ReferralRate { get; set; }
    public int? IdReferralAgent { get; set; }
    public string? ReferralAgentName { get; set; }
}
