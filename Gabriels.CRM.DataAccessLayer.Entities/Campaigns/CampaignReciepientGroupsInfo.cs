using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Campaigns
{
	public class CampaignReciepientGroupsInfo
	{
		public int IdCampaign { get; set; }
		public int IdDripEmail { get; set; }
		public string IdStatusGroups { get; set; }
		public string IdLeadTypeGroups { get; set; }
		public string IdContactTypeGroups { get; set; }
		public string IdContacts { get; set; }
		public string IdTagGroups { get; set; }
		public int ProcessStatus { get; set; }
		public string ScheduledDateTime { get; set; }
		public string DateCreated { get; set; }
		public List<KeyValuePair<int, string>> ContactsInfo { get; set; }
		public string CampaignName { get; set; }
		public string CampaignEmailSubject { get; set; }
		public string CampaignPublicAccessToken { get; set; }
	}
}
