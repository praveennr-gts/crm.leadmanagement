namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LatestLeadMessageInfo
	{
		public string Name { get; set; }
		public int? IdLead { get; set; }
		public int? IdContact { get; set; }
		public string Message { get; set; }
		public int RecordType { get; set; }
		public string Title { get; set; }
		public string IdRecord { get; set; }
		public string DateCreated { get; set; }
		public string PropertyLink { get; set; }
		public string LeadAggregationSource { get; set; }
		public string PropertyAddress { get; set; }
		public string ListingDetails { get; set; }
		public bool? IsFollowUpEmailSent { get; set; }
		public string ContactEmail { get; set; }
		public string ContactPhone { get; set; }
		public string AgentName { get; set; }
	}
}
