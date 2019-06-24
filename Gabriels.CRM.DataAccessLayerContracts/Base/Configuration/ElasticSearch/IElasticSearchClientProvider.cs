using Nest;

namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch
{
	public interface IElasticSearchClientProvider
	{
		ElasticClient GetClient();
	}
}
