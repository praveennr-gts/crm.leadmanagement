using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadReferralInfo : IEntity
	{
		public int? IdReferral { get; set; }
		public string Date { get; set; }
		public string ReferralSource { get; set; }
		public string ReferringAgent { get; set; }
		public string ReceivingBroker { get; set; }
		public string BrokerContact { get; set; }
		public string PhoneNo { get; set; }
		public string ClientName { get; set; }
		public string ClientPhoneNo { get; set; }
		public string Service { get; set; }
		public string Address { get; set; }
		public string Category { get; set; }
		public decimal? AgentFee { get; set; }
		public string FollowUp { get; set; }
		public decimal? ReferralDueOut { get; set; }
		public string Notes { get; set; }
		public string Status { get; set; }
		public decimal? ContractPrice { get; set; }
		public string ClosingDate { get; set; }
		public decimal? SalePrice { get; set; }
		public decimal? ActionCommission { get; set; }
		public decimal? ReferralReceived { get; set; }
		public decimal? ReferralPaidOut { get; set; }
		public string Property { get; set; }
		public decimal? PaidToCartus { get; set; }
		public decimal? PaidToAgent { get; set; }
		public string CheckMailed { get; set; }
		public string ReferralType { get; set; }
		public int? IdLead { get; set; }
		public string LeadName { get; set; }
		public string Comments { get; set; }
		public string IdAgent { get; set; }
		public string AgentName { get; set; }
		public string Registered { get; set; }
		public int TotalRecords { get; set; }
    }
}
