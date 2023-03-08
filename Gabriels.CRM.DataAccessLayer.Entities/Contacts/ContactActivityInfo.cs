namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactActivityInfo
	{
		public int IdLeadActivity { get; set; }
		
		public int IdContact { get; set; }

		public int ActivityType { get; set; }
		
		public string ActivityDescription { get; set; }
		
		public string ContactName { get; set; }
		
		public string IdAgent { get; set; }
		
		public string AgentName { get; set; }
		
		public string ActivityDoneBy { get; set; }        
		
		public string DateCreated { get; set; }
		
		public string Comments { get; set; }
		
		public string ValidationStatus { get; set; }
		
		public int IdCampaignEmail { get; set; }
		
		public int IdDripEmail { get; set; }
		
		public bool? HasEmailPreviewData { get; set; }

		public bool? AllowsReply { get; set; }

		public int DaysNoAction { get; set; }
	}
}
