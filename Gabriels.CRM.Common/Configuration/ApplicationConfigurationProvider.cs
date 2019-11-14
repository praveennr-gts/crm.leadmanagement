using System.Configuration;

namespace Gabriels.CRM.Common.Configuration
{
	public class ApplicationConfigurationProvider : IApplicationConfigurationProvider
	{
		public int GetSamlSkewMinutes()
		{
			return int.Parse(ConfigurationManager.AppSettings["SamlSkewMinutes"]);
		}
	}
}
