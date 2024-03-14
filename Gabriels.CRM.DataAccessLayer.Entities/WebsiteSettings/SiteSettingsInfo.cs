namespace Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings
{
	public class SiteSettingsInfo
	{
		public int IdWebsite { get; set; }
		public int IdAccount { get; set; }
		public int IdAccountGroup { get; set; }
		public string Name { get; set; }
		public string Title { get; set; }
		public string ThemeName { get; set; }
		public string LogoUrl { get; set; }
		public string LoginBackgroundImageUrl { get; set; }
		public string LoginPageLayout { get; set; }
		public int BrandingHeight { get; set; }
		public string FavIconUrl { get; set; }
		public string GoogleMapKey { get; set; }
		public string Configuration { get; set; }
		public string AgentHelpIconInfo { get; set; }
		public string EmailServiceUrl { get; set; }
		public string AdminV4SSOUrl { get; set; }
		public int UTCOffSetMinutes { get; set; }
		public string WebsiteURL { get; set; }

		public string StripeUrl { get; set; }
		public string StripePublishableApiKeyAgentWebsite { get; set; }
		public string StripePublishableApiKeyPropertyWebsite { get; set; }
		public string StripeSecretApiKeyAgentWebsite { get; set; }
		public string StripeSecretApiKeyPropertyWebsite { get; set; }
		public string StripeSubscriptionFullVelocityPriceId { get; set; }
		public string StripeSubscriptionAgentWebsitePriceId { get; set; }		
		public string StripeCustomDomainPriceId { get; set; }
		public string StripeSSLCertificatePriceId { get; set; }
		public string StripeImageUrl { get; set; }
	}
}
