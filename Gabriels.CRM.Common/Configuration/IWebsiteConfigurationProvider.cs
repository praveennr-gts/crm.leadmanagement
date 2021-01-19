namespace Gabriels.CRM.Common.Configuration
{
	public interface IWebsiteConfigurationProvider
	{
		int GetOverrideIdWebsite(int idWebsite);

		System.Collections.Generic.IReadOnlyDictionary<int, int> WebsiteOverrides { get; }

		bool IsMobile { get; }
	}
}
