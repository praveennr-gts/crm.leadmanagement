using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	/// <summary>
	/// The broker website studio's Media Carousel. Every operation comes from the shared base; this
	/// class only says which procedures to call.
	/// </summary>
	public class BrokerWebsiteMediaCarouselDAL : WebsiteMediaCarouselDAL, IBrokerWebsiteMediaCarouselDAL
	{
		public BrokerWebsiteMediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public BrokerWebsiteMediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, 
				elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
		}

		protected override string ProcedurePrefix => "usp_CRM_BrokerWebsiteMediaCarousel_";
	}
}
