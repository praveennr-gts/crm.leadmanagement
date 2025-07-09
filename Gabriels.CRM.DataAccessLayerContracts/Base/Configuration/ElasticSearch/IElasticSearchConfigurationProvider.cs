using Gabriels.CRM.Common.Entities.DataMiddleware;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch
{
	public interface IElasticSearchConfigurationProvider
	{
		bool ClearCache();

		string GetAlias(ElasticSearchType type);

		string GetUri(ElasticSearchType type);

		ConnectionDetails GetConnectionDetails(ElasticSearchType type);
	}
}
