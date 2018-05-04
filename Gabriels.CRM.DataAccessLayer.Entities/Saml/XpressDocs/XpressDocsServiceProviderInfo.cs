using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs
{
	public class XpressDocsServiceProviderInfo : IEntity
	{
		[AutoMapper.Id]
		public int IdServiceProvider { get; set; }

		public string IssuerId { get; set; }

		public string CompanyId { get; set; }

		public int IdWebsite { get; set; }

		public string SSOHttpRedirectBinding { get; set; }
	}
}
