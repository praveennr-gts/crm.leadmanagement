using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	/// <summary>
	/// The broker website studio's Media Carousel: the shared operations against the BrokerWebsite
	/// procedures, plus the feed-check flags only the brokerage carousel has.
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
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		protected override string ProcedurePrefix => "usp_CRM_BrokerWebsiteMediaCarousel_";

		// ---- auto-activate and feed check - the brokerage carousel only ----

		public async Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>(Procedure("GetAutoActivateNewListingSlides"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate)
			=> await ExecuteAsync(Procedure("SetAutoActivateNewListingSlides"), new
			{
				IdAppUser = idAppUser,
				AutoActivate = autoActivate
			});

		public async Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>(Procedure("GetHasNewListingsBeenAdded"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetHasNewListingsBeenAddedAsync(int idAppUser, bool hasNewListingsBeenAdded)
			=> await ExecuteAsync(Procedure("SetHasNewListingsBeenAdded"), new
			{
				IdAppUser = idAppUser,
				HasNewListingsBeenAdded = hasNewListingsBeenAdded
			});

		public async Task<DateTime?> GetLastFeedListingIdsCheckUtcAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<DateTime?>(Procedure("GetLastFeedListingCheckUtc"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetLastFeedListingIdsCheckUtcAsync(int idAppUser, DateTime utcNow)
			=> await ExecuteAsync(Procedure("SetLastFeedListingIdsCheckUtc"), new
			{
				IdAppUser = idAppUser,
				LastFeedListingIdsCheckUtc = utcNow
			});

		[Obsolete]
		public async Task<string> GetFeedListingIdsAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>(Procedure("GetFeedListingIds"), new
			{
				IdAppUser = idAppUser
			});

		[Obsolete]
		public async Task<int> SetFeedListingIdsAsync(int idAppUser, string feedListingIds)
			=> await ExecuteAsync(Procedure("SetFeedListingIds"), new
			{
				IdAppUser = idAppUser,
				FeedListingIds = feedListingIds
			});
	}
}
