using Nest;

namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch
{
	using Gabriels.CRM.Common.Entities.Enums;

	public interface IElasticSearchClientProvider
	{
		ElasticClient GetClient(ElasticSearchType type = ElasticSearchType.Contacts);
	}
}
