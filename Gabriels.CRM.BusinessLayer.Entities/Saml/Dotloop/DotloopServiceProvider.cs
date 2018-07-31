
namespace Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop
{
	public class DotloopServiceProvider
	{
		public int IdServiceProvider { get; set; }

		public string IssuerId { get; set; }

		public string CompanyId { get; set; }

		public int IdWebsite { get; set; }

		public string SSOHttpRedirectBinding { get; set; }
	}
}
