using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.ListingSearch
{
	class ListingSearchDAL : BaseDataAccessLayer, IListingSearchDAL
	{
		public ListingSearchDAL(ICRMListingAlertSqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public Task<int> ResetListingSearchAsync(int idAppUserContext, int idCampaign, bool reset)
		{
			return ExecuteAsync("usp_CRM_UpdateListingSearch_Reset", new { IdAppUserContext = idAppUserContext, IdCampaign = idCampaign, Reset = reset });
		}

		public Task<int> UpdateListingSearchFiltersAsync(int idAppUserContext, int idCampaign, string serializedSearchParameters)
		{
			return ExecuteAsync("usp_CRM_UpdateListingSearch_SearchParameters", new { IdAppUserContext = idAppUserContext, IdCampaign = idCampaign, SerializedSearchParameters = serializedSearchParameters });
		}
		public Task<int> UpdateListingSearchStatusAsync(int idAppUserContext, int idCampaign, bool status)
		{
			return ExecuteAsync("usp_CRM_UpdateListingSearch_Status", new { IdAppUserContext = idAppUserContext, IdCampaign = idCampaign, Active = status });
		}

		public async Task<int> UpdateListingSearchCampaignAsync(int idAppUser, int idAccountGroup, int idCampaign, string idAgent, string name, IEnumerable<IntValueInfo> idContacts, int? frequency, int? idAlertType, int? idTemplate)
		{
			return await ExecuteAsync("usp_CRM_UpdateCampaign_ListingSearch", new
			{
				IdCampaign = idCampaign,
				IdAppUser = idAppUser,
				IdAccountGroup = idAccountGroup,
				IdAgent = idAgent,
				Name = name,
				idContact = idContacts.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				Frequency = frequency,
				IdAlertType = idAlertType,
				IdTemplate = idTemplate
			});
		}
		public async Task<int> DeleteListingSearchCampaignAsync(int idAppUserContext, int idCampaign, string idAgent)
		{
			return await ExecuteAsync("usp_CRM_DeleteCampaign_ListingSearch", new
			{
				IdAppUserContext = idAppUserContext,
				IdCampaign = idCampaign,
				IdAgent = idAgent
			});
		}

		public async Task<int> AddLeadCampaignAsync(int idAppUserContext, int idAccountGroup, string createdBy, string name, IEnumerable<IntValueInfo> idContacts, int frequency, int idTemplate, int idAlertType, string serializedSearchParameters, bool? active)
		{
			var campaign = await QueryFirstOrDefaultAsync<CampaignInfo>("usp_CRM_CreateCampaign_ListingSearch", new
			{
				IdAppUserContext = idAppUserContext,
				Name = name,
				SerializedSearchParameters = serializedSearchParameters,
				IdAccountGroup = idAccountGroup,
				IdTemplate = idTemplate,
				IdAlertType = idAlertType,
				CreatedBy = createdBy,
				Active = active,
				Frequency = frequency,
				idContact = idContacts.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType)
			});
			return campaign.IdCampaign;
		}
	}
}
