
namespace Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop
{
	public class DotloopServiceProvider
	{
		public int IdServiceProvider { get; set; }

		public int IdWebsite { get; set; }

		public string Issuer { get; set; }

		public int AssertionExpirationMinutes { get; set; }

		public string Audience { get; set; }

		public string Subject { get; set; }

		public string Recipient { get; set; }

		public string Certificate { get; set; }

		public string CertificatePassword { get; set; }
	}
}
