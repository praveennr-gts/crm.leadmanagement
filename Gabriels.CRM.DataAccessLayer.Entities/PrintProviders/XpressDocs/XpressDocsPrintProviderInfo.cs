
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.PrintProviders.XpressDocs
{
	public class XpressDocsPrintProviderInfo
	{
		[AutoMapper.Id]
		public int IdPrintProvider { get; set; }

		public int IdWebsite { get; set; }

		public string PrintApiEndpointUri { get; set; }
	}
}
