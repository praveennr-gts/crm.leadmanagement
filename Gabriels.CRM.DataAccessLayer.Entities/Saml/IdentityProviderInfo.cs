using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Saml
{
	public class IdentityProviderInfo: IEntity
	{
		[AutoMapper.Id]
		public int IdIdentityProvider { get; set; }

		public string IssuerId { get; set; }

		public string ServiceProviderEntityId { get; set; }

		public string Certificate { get; set; }

		public string NameIdFormat { get; set; }

		public string SSOHttpRedirectBinding { get; set; }

		public string SSOHttpPostRedirectBinding { get; set; }
	}
}
