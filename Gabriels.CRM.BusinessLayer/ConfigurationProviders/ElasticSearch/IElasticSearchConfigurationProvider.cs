namespace Gabriels.CRM.BusinessLayer.ConfigurationProviders.ElasticSearch
{
	public interface IElasticSearchConfigurationProvider
	{
		int IdWebsite { get; }

		string Uri { get; }

		string Alias { get; }
	}
}
