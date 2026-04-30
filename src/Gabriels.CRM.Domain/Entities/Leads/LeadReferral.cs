namespace Gabriels.CRM.Domain.Entities.Leads;

public class LeadReferral
{
    public int IdReferral { get; set; }
    public string Date { get; set; } = string.Empty;
    public string ReferralSource { get; set; } = string.Empty;
    public string ReferringAgent { get; set; } = string.Empty;
    public string ReceivingBroker { get; set; } = string.Empty;
    public string BrokerContact { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ClientPhoneNo { get; set; } = string.Empty;
    public string Service { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal AgentFee { get; set; }
    public string FollowUp { get; set; } = string.Empty;
    public decimal ReferralDueOut { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal ContractPrice { get; set; }
    public string ClosingDate { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public decimal ActionCommission { get; set; }
    public decimal ReferralReceived { get; set; }
    public decimal ReferralPaidOut { get; set; }
    public string Property { get; set; } = string.Empty;
    public decimal PaidToCartus { get; set; }
    public decimal PaidToAgent { get; set; }
    public string CheckMailed { get; set; } = string.Empty;
    public string ReferralType { get; set; } = string.Empty;
    public int IdLead { get; set; }
    public string LeadName { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string IdAgent { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string Registered { get; set; } = string.Empty;
    public int TotalResults { get; set; }
}
