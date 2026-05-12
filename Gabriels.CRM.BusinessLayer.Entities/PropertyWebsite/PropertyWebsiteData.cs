namespace Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite
{
	public class PropertyWebsiteData
	{
		public int IdRequest { get; set; }
		public string DateCreated { get; set; }
		public string DateExpired { get; set; }
		public string RenewedDate { get; set; }
		public int IdPropertyWebsite { get; set; }
		public int ProcessStatus { get; set; }
		public int? IdTemplate { get; set; }
		public string WebsiteUrl { get; set; }
		public string OpenHousePortalUrl { get; set; }
		public string DedicatedDomain { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public string ResponseLog { get; set; }
        public bool AddSSLCertificate { get; set; }
        public int? SubscriptionPlanType { get; set; }
        public string SubscriptionId { get; set; }
		public string PrimaryColor { get; set; }
        public int? RenewalStatus { get; set; }
    }
}
