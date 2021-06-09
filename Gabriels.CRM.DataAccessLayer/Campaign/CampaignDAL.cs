using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Campaigns;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Campaign
{
	using Gabriels.CRM.Common.Entities.Enums;

	class CampaignDAL : BaseDataAccessLayer, ICampaignDAL
	{
		public CampaignDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime, int idAppUserContext)
		{
			return await ExecuteAsync("usp_CRM_UpdateCampaignScheduledDateTime", new { IdCampaign = idCampaign, ScheduledDateTime = scheduledDateTime, IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<ListingSearchCampaignInfo>> GetListingSearchCampaignsByIdContactAsync(int idContact, int idAppUserContext)
		{
			return await QueryAsync<ListingSearchCampaignInfo>("usp_CRM_GetCampaignByIdContact",
				new { 
				IdContact = idContact,
				IdAppUserContext = idAppUserContext,
				IdCampaignType = (int)CampaignType.ListingSearch 
			});
		}

		public async Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsByIdContactAsync(int idContact, int idAppUserContext)
		{
			return await QueryAsync<DripMarketingCampaignInfo>("usp_CRM_GetCampaignByIdContact",
				new
				{
					IdContact = idContact,
					IdAppUserContext = idAppUserContext,
					IdCampaignType = (int)CampaignType.DripMarketing
				});
		}

		public async Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsByIdListingAsync(string idListing, int idAppUserContext)
		{
			return await QueryAsync<DripMarketingCampaignInfo>("usp_CRM_GetCampaignsByIdListing",
				new
				{
					IdListing = idListing,
					IdAppUserContext = idAppUserContext
				});
		}

		public async Task<int> GetCampaignEmailCountSentTodayByUserAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_GetUserTodayEmailSentCount", new
			{
				IdAppUserContext = idAppUserContext
			});
		}
	}
}
