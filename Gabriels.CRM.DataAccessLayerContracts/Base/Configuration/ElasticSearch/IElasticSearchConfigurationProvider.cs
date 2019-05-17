namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch
{
	public interface IElasticSearchConfigurationProvider
	{
		int IdWebsite { get; }

		string Uri { get; }

		string Alias { get; }

		bool Enabled { get; }

		string GetAlias(string type);
	}
}
