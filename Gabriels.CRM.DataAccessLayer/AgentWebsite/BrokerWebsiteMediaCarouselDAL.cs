using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	/// <summary>
	/// The broker website studio's Media Carousel. Every operation comes from the shared base apart
	/// from GetSlidesReadOnlyAsync, whose procedure call differs; otherwise this class only says which
	/// procedures to call.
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

		/// <summary>
		/// The same rows as GetSlidesAsync, without the procedure's one side effect: marking the
		/// brokerage's trial period as visited (BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited).
		/// </summary>
		/// <param name="idAppUser">The user whose carousel is read.</param>
		/// <param name="type">The slide type to read; null or empty reads every type.</param>
		/// <returns>The carousel's slide rows.</returns>
		/// <remarks>
		/// Needs deployment script 22, which adds @MarkBrokerWebsiteVisited. Against the procedure
		/// without it the call fails.
		/// </remarks>
		public override async Task<IEnumerable<SlideInfo>> GetSlidesReadOnlyAsync(int idAppUser, string type)
			=> await QueryAsync<SlideInfo>(Procedure("GetSlides"), new
			{
				IdAppUser = idAppUser,
				Type = !string.IsNullOrWhiteSpace(type) ? type : null,
				MarkBrokerWebsiteVisited = false
			});
	}
}
