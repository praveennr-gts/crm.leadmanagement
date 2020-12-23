using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class ListingLead
	{
		public Website Website { get; set; }
		public int IdContact { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string Phone { get; set; }
		public int IdContactStatus { get; set; }
		public int IdLeadType { get; set; }
		public string InquiryDate { get; set; }
		public string InquiryMessage { get; set; }
		public string RequestDateTime { get; set; }
		public string ReferrerURL { get; set; }
	}
}
