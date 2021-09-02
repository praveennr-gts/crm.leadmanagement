using System.Collections.Generic;
namespace Gabriels.CRM.DataAccessLayer.Entities.Campaigns
{
	public class ListingSearchCampaignInfo : CampaignInfo
	{
		public int Frequency { get; set; }
		public string SerializedSearchParameters { get; set; }
		public int IdLead { get; set; }
		public string LeadName { get; set; }
		public List<int> IdContacts { get; set; }
		public string DateUnsubscribed { get; set; }
		public int IdAlertType { get; set; }
		public int IdTemplate { get; set; }
		public string TemplateName { get; set; }
	}
}
