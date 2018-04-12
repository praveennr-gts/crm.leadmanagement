using System.Security.Cryptography.X509Certificates;

namespace Gabriels.CRM.BusinessLayer.Entities.Saml
{
	public class IdentityProvider
	{
		public string IssuerId { get; set; }

		public string ServiceProviderEntityId { get; set; }

		public X509Certificate2 Certificate { get; set; }

		public string NameIdFormat { get; set; }

		public string SSOHttpRedirectBinding { get; set; }

		public string SSOHttpPostRedirectBinding { get; set; }
	}
}
