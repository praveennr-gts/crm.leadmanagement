namespace Gabriels.CRM.BusinessLayer.ConfigurationProviders.ElasticSearch
{
	public interface IElasticSearchConfigurationProvider
	{
		string Uri { get; }

		string Alias { get; }
	}
}
