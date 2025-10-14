using System.Configuration;

namespace Gabriels.CRM.Common.Configuration
{
	public class ApplicationConfigurationProvider : IApplicationConfigurationProvider
	{
		public int GetSamlSkewMinutes()
		{
			//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be handled better => see CRMListingsSqlConfigurationProvider as an example
			return int.Parse(ConfigurationManager.AppSettings["SamlSkewMinutes"]);
		}
	}
}
