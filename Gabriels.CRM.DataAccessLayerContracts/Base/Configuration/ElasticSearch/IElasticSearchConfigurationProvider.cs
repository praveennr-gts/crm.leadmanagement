using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.Common.Enums;

namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch
{
	public interface IElasticSearchConfigurationProvider
	{
		int IdWebsite { get; }

		bool Enabled { get; }

		string GetAlias(ElasticSearchType type);

		string GetUri(ElasticSearchType type);

		ConnectionDetails GetConnectionDetails(ElasticSearchType type);
	}
}
