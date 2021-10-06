namespace Gabriels.CRM.BusinessLayer.Entities.Campaigns
{
	public class MassEmailCampaign : Campaign
	{
		public int ProcessStatus { get; set; }
		public string ScheduledDateTime { get; set; }
		public string PublicAccessToken { get; set; } //for social share link 
	}
}
