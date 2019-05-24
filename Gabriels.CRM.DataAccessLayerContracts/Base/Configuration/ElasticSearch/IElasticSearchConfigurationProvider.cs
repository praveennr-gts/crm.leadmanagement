using Gabriels.CRM.DataAccessLayer.Entities.Enums;

namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch
{
	public interface IElasticSearchConfigurationProvider
	{
		int IdWebsite { get; }

		bool Enabled { get; }

		string GetAlias(ElasticSearchType type);

		string GetUri(ElasticSearchType type);
	}
}
