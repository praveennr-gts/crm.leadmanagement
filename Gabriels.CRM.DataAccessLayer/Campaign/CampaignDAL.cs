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
	using Gabriels.CRM.BusinessLayer.Entities.Common;
	using Gabriels.CRM.Common.Entities.Enums;
	using Gabriels.CRM.DataAccessLayer.Utilities;
	using System.Data;
	using System.Linq;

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
				new
				{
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

		public async Task<QueueDripEmailPendingInfo> GetQueueDripEmailPendingAsync(int idCampaign)
		{
			return await QueryFirstOrDefaultAsync<QueueDripEmailPendingInfo>("usp_CRM_GetQueueDripEmailPending", new
			{
				IdCampaign = idCampaign
			});
		}

		public async Task<int> UpdateQueueDripEmailAsync(int idDripEmail, string subject, string body)
		{
			return await ExecuteAsync("usp_CRM_UpdateQueueDripEmail", new
			{
				IdDripEmail = idDripEmail,
				Body = body,
				Subject = subject
			});
		}

		public async Task<int> UpdateDripEmailStatusAsync(int idDripEmail, int processStatus)
		{
			return await ExecuteAsync("usp_Utility_UpdateDripEmailStatus", new
			{
				IdDripEmail = idDripEmail,
				ProcessStatus = processStatus
			});
		}

		public async Task<int> UpdateCampaignStatusAsync(int idCampaign, int idAppUserContext, bool status)
		{
			return await ExecuteAsync("usp_CRM_UpdateCampaign", new
			{
				IdAppUserContext = idAppUserContext,
				IdCampaign = idCampaign,
				Active = status,
			});
		}

		public async Task<IEnumerable<ListingSearchCampaignInfo>> GetListingSearchesAsync(int idAppUserContext,int idCampaignType)
		{
			var result = await QueryAsync<ListingSearchCampaignInfo>("usp_CRM_GetCampaigns",
				new
				{
					IdCampaignType = idCampaignType,
					IdAppUserContext = idAppUserContext
				});
			return result;
		}

		public async Task<Tuple<IEnumerable<MassEmailCampaignInfo>, int>> GetMassEmailCampaignAsync(int idAppUserContext, int idCampaignType, int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending)
		{
			var resultSets = await QueryMultipleAsync<MassEmailCampaignInfo, int>("usp_CRM_GetCampaigns", 
				new {
					IdAppUserContext = idAppUserContext,
					IdCampaignType = idCampaignType,
					RecordsFrom = recordsFrom,
					RecordsTo = recordsTo,
					ShowActive = showActive,
					SearchTerm = searchTerm,
					OrderBy = orderBy,
					OrderAscending = orderAscending
				});

			return new Tuple<IEnumerable<MassEmailCampaignInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsAsync(int idAppUserContext, int idCampaignType)
		{
			return await QueryAsync<DripMarketingCampaignInfo>("usp_CRM_GetCampaigns",
				new
				{
					IdCampaignType = idCampaignType,
					IdAppUserContext = idAppUserContext
				});
		}

		public async Task<ListingSearchCampaignInfo> GetListingSearchByIdAsync(int idAppUserContext, int idCampaign)
		{
			return await QueryFirstOrDefaultAsync<ListingSearchCampaignInfo>("usp_CRM_GetCampaignById", new
			{
				IdCampaign = idCampaign,
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<IEnumerable<CampaignEmailInfo>> GetCampaignEmailsAsync(int idCampaign, int idContact)
		{
			return await QueryAsync<CampaignEmailInfo>("usp_CRM_GetCampaignEmails", new
			{
				IdCampaign = idCampaign,
				IdContact = idContact
			});
		}

		public async Task<IEnumerable<CampaignEmailImpressionInfo>> GetCampaignEmailImpressionsAsync(int idCampaign, int idContact)
		{
			return await QueryAsync<CampaignEmailImpressionInfo>("usp_CRM_GetCampaignEmailImpressions", new
			{
				IdCampaign = idCampaign,
				IdContact = idContact
			});
		}

		public async Task<int> UpdateDripMarketingCampaignAsync(int idDripEmail, string subject, string body, string processStatus)
		{
			return await ExecuteAsync("usp_CRM_UpdateDripEmail", new
			{
				IdDripEmail = idDripEmail,
				Subject = subject,
				Body = body,
				ProcessStatus = processStatus
			});
		}

		public async Task<int> AddDripMarketingCampaignAsync(int idAppUserContext,int idContact, int idDripMarketingWorkflow,string createdby, string startDate, string idListing, int idCampaignType, string idAgent)
		{
			return await ExecuteAsync("usp_CRM_CreateCampaign_DripMarketing", new
			{
				IdAppUserContext = idAppUserContext,
				IdContact = idContact,
				IdDripMarketingWorkflow = idDripMarketingWorkflow,
				CreatedBy = createdby,
				StartDate = startDate,
				IdListing = idListing,
				IdAgent = idAgent,
				IdCampaignType = idCampaignType
			});
		}

		public async Task<int> AddMassEmailCampaignAsync(int idAppUserContext,string campaignName, string createdby,int idAccountGroup,int idEmailTemplate, string previewEmailHtml, string previewEmailSubject, bool postToYapmo)
		{
			var campaign = await QueryFirstOrDefaultAsync<CampaignInfo>("usp_CRM_CreateCampaign_MassEmail", new
			{
				Name = campaignName,
				CreatedBy = createdby,
				PreviewEmailHTML = previewEmailHtml,
				IdAccountGroup = idAccountGroup,
				PreviewEmailSubject = previewEmailSubject,
				IdAppUserContext = idAppUserContext,
				PostToYapmo = postToYapmo,
				IdEmailTemplate = idEmailTemplate
			});
			return campaign.IdCampaign;
		}

		public async Task<CampaignReciepientGroupsInfo> GetMassEmailRecipientGroupsAsync(int idAppUserContext, int idCampaign)
		{
			return await QueryFirstOrDefaultAsync<CampaignReciepientGroupsInfo>("usp_CRM_GetCampaignMassEmailById", new
			{
				IdCampaign = idCampaign,
				IdAppUserContext = idAppUserContext
			});
		}
	}
}
