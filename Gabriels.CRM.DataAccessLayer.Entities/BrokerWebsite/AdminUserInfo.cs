namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
	public class AdminUserInfo
	{
		public int IdAppUser { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string ProfileImageUrl { get; set; }
		public bool Active { get; set; }
        public string TemplateHeaderLogo { get; set; }
        public string WebsiteUrl { get; set; }
        public int IdAppUserContext { get; set; }
    }
}
