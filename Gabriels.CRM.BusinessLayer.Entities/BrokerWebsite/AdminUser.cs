namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite
{
	public class AdminUser
	{
		public int IdAppUser { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string ProfileImageUrl { get; set; }
		public bool Active { get; set; }
	}
}
