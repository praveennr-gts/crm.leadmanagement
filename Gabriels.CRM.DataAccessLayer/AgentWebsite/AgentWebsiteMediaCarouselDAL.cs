using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	/// <summary>
	/// The agent website studio's Media Carousel. Every operation comes from the shared base; this
	/// class only says which procedures to call.
	/// </summary>
	public class AgentWebsiteMediaCarouselDAL : WebsiteMediaCarouselDAL, IAgentWebsiteMediaCarouselDAL
	{
		public AgentWebsiteMediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public AgentWebsiteMediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, 
				elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
		}

		protected override string ProcedurePrefix => "usp_CRM_AgentWebsiteMediaCarousel_";
	}
}
