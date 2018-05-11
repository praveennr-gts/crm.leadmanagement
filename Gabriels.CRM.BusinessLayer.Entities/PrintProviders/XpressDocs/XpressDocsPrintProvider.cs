namespace Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs
{
	public class XpressDocsPrintProvider
	{
		public int IdPrintProvider { get; set; }

		public int IdWebsite { get; set; }

		public string PrintApiEndpointUri { get; set; }
	}
}
