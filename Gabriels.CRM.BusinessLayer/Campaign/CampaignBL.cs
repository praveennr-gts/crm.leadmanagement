using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Campaigns;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayerContracts.Campaigns;

namespace Gabriels.CRM.BusinessLayer.Campaigns
{
	public class CampaignBL : BaseBL, ICampaignBL
	{
		private readonly ICampaignDAL _campaignDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IListingSearchFilters _listingSearchFilters;

		public CampaignBL(ICampaignDAL campaignDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_campaignDAL = campaignDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public CampaignBL(ICampaignDAL campaignDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IListingSearchFilters listingSearchFilters)
		{
			_campaignDAL = campaignDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_listingSearchFilters = listingSearchFilters;

		}

		public async Task<bool> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var convertToServerTimeZone = _timeZoneBL.ConvertToServerTimeZone(scheduledDateTime, user.UTCOffsetMinutes);

			return convertToServerTimeZone != null && await _campaignDAL.UpdateCampaignScheduledDateTimeAsync(idCampaign, (DateTime)convertToServerTimeZone, _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext) > 0;
		}


		public async Task<IEnumerable<ListingSearchCampaign>> GetListingSearchCampaignsByIdContactAsync(int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = Mapper.Map<IEnumerable<ListingSearchCampaign>>(await _campaignDAL.GetListingSearchCampaignsByIdContactAsync(idContact, user.CurrentContext.IdAppUserContext));

			result.ToList()?.ForEach(listingSearchCampaign =>
			{
				listingSearchCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											listingSearchCampaign.DateCreated, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? string.Empty;
				listingSearchCampaign.DateUnsubscribed = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											listingSearchCampaign.DateUnsubscribed, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				listingSearchCampaign.SerializedFilters = _listingSearchFilters.ToJson(listingSearchCampaign.SerializedFilters);
			});

			return result;

		}

		public async Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsByIdContactAsync(int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = Mapper.Map<IEnumerable<DripMarketingCampaign>>(await _campaignDAL.GetDripMarketingCampaignsByIdContactAsync(idContact, user.CurrentContext.IdAppUserContext));

			result.ToList()?.ForEach(dripCampaign =>
			{
				dripCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											dripCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
			});

			return result;
		}

		public async Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsByIdListingAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = Mapper.Map<IEnumerable<DripMarketingCampaign>>(await _campaignDAL.GetDripMarketingCampaignsByIdListingAsync(idListing, user.CurrentContext.IdAppUserContext));

			result.ToList()?.ForEach(dripCampaign =>
			{
				dripCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											dripCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
			});

			return result;
		}

		public async Task<int> GetCampaignEmailCountSentTodayByUserAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _campaignDAL.GetCampaignEmailCountSentTodayByUserAsync(user.CurrentContext.IdAppUserContext);
		}

		public async Task<QueueDripEmailPending> GetQueueDripEmailPendingAsync(int idCampaign)
		{
			return Mapper.Map<QueueDripEmailPending>(await _campaignDAL.GetQueueDripEmailPendingAsync(idCampaign));
		}

		public async Task<bool> UpdateQueueDripEmailAsync(int idDripEmail, string subject, string body)
		{
			var result = await _campaignDAL.UpdateQueueDripEmailAsync(idDripEmail, subject, body);
			return result > 0;
		}

		public async Task<bool> UpdateDripEmailStatusAsync(int idDripEmail, int processStatus)
		{
			var result = await _campaignDAL.UpdateDripEmailStatusAsync(idDripEmail, processStatus);
			return result > 0;
		}

		public async Task<bool> UpdateCampaignStatusAsync(int idCampaign, bool status)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			string active = status ? "Y" : "N";
			var result = await _campaignDAL.UpdateCampaignStatusAsync(idCampaign, user.CurrentContext.IdAppUserContext, active);
			return result > 0;
		}

		public async Task<IEnumerable<ListingSearchCampaign>> GetListingSearchesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			int idCampaignType = (int)CampaignType.ListingSearch;
			var result = Mapper.Map<IEnumerable<ListingSearchCampaign>>(await _campaignDAL.GetListingSearchesAsync(user.CurrentContext.IdAppUserContext, idCampaignType));
			result.ToList()?.ForEach(listingSearchCampaign =>
			{
				listingSearchCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											listingSearchCampaign.DateCreated, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? String.Empty;
				listingSearchCampaign.DateUnsubscribed = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingSearchCampaign.DateUnsubscribed,
										user.UTCOffsetMinutes), DateFormat);
				listingSearchCampaign.Active = listingSearchCampaign.Active == "True" ? "Y" : "N";
			});
			return result;
		}

		public async Task<Tuple<IEnumerable<MassEmailCampaign>, int>> GetMassEmailCampaignAsync(int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			int idCampaignType = (int)CampaignType.MassEmail;
			var result = await _campaignDAL.GetMassEmailCampaignAsync(user.CurrentContext.IdAppUserContext, idCampaignType, recordsFrom, recordsTo, showActive, searchTerm, orderBy, orderAscending);
			result.Item1.ToList()?.ForEach(massEmailCampaign =>
			{
				massEmailCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											massEmailCampaign.DateCreated, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? String.Empty;
				massEmailCampaign.ScheduledDateTime = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(massEmailCampaign.ScheduledDateTime, user.UTCOffsetMinutes)) ?? String.Empty;
			});
			return new Tuple<IEnumerable<MassEmailCampaign>, int>(Mapper.Map<IEnumerable<MassEmailCampaign>>(result.Item1), result.Item2);
		}
		public async Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			int idCampaignType = (int)CampaignType.DripMarketing;
			var result = Mapper.Map<IEnumerable<DripMarketingCampaign>>(await _campaignDAL.GetDripMarketingCampaignsAsync(user.CurrentContext.IdAppUserContext, idCampaignType));
			result.ToList()?.ForEach(dripMarketingCampaign =>
			{
				dripMarketingCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											dripMarketingCampaign.DateCreated, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? String.Empty;
				dripMarketingCampaign.StartDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											dripMarketingCampaign.StartDate, user.UTCOffsetMinutes), DateTimeFormat) ?? String.Empty;				
			});
			return result;
		}

		public async Task<ListingSearchCampaign> GetListingSearchByIdAsync(int id)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = Mapper.Map<ListingSearchCampaign>(await _campaignDAL.GetListingSearchByIdAsync(user.CurrentContext.IdAppUserContext, id));
			if (result != null)
			{
				result.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											result.DateCreated, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? String.Empty;
				result.DateUnsubscribed = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(result.DateUnsubscribed,
										user.UTCOffsetMinutes), DateFormat);
				result.Active = result.Active == "True" ? "Y" : "N";
				result.CreatorName = string.IsNullOrEmpty(result.CreatorName) ? "" : result.CreatorName;
			}
			return result;
		}

		public async Task<IEnumerable<CampaignEmail>> GetCampaignEmailsAsync(int idCampaign, int idContact)
		{
			return Mapper.Map<IEnumerable<CampaignEmail>>(await _campaignDAL.GetCampaignEmailsAsync(idCampaign, idContact));
		}

		public async Task<IEnumerable<CampaignEmailImpression>> GetCampaignEmailImpressionsAsync(int idCampaign, int idContact)
		{
			return Mapper.Map<IEnumerable<CampaignEmailImpression>>(await _campaignDAL.GetCampaignEmailImpressionsAsync(idCampaign, idContact));
		}

		public async Task<bool> UpdateDripMarketingCampaignAsync(int idDripEmail, string subject, string body, string processStatus)
		{
			var result = await _campaignDAL.UpdateDripMarketingCampaignAsync(idDripEmail, subject, body, processStatus);
			return result > 0;
		}

		public async Task<bool> AddDripMarketingCampaignAsync(int idContact, int idDripMarketingWorkflow, string startDate, string idListing, int idCampaignType)
		{
			var user = _applicationUserProvider.GetApplicationUser();			
			var serverStartDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate), user.UTCOffsetMinutes);
			var idAgent = user.CurrentContext.IdAgent;
			string strIdAgent = string.IsNullOrEmpty(idAgent) ? "" : idAgent;
			var result = await _campaignDAL.AddDripMarketingCampaignAsync(user.CurrentContext.IdAppUserContext, idContact, idDripMarketingWorkflow, user.IdUser, (DateTime)serverStartDate, idListing, idCampaignType, strIdAgent);
			return result > 0;
		}

		public async Task<int> AddMassEmailCampaignAsync(string campaignName, int idEmailTemplate, string previewEmailHtml, string previewEmailSubject, bool postToYapmo = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			string createdby = user.IdUser;
			int intpostToYapmov = postToYapmo ? 1 : 0;
			return await _campaignDAL.AddMassEmailCampaignAsync(user.CurrentContext.IdAppUserContext, campaignName, createdby, user.CurrentContext.IdAccountGroup, idEmailTemplate, previewEmailHtml, previewEmailSubject, intpostToYapmov);
		}

		public async Task<CampaignReciepientGroups> GetMassEmailRecipientGroupsAsync(int idCampaign)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = Mapper.Map<CampaignReciepientGroups>(await _campaignDAL.GetMassEmailRecipientGroupsAsync(user.CurrentContext.IdAppUserContext, idCampaign));
			if (result != null)
			{
				result.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(result.DateCreated, user.UTCOffsetMinutes)) ?? String.Empty;
				result.ScheduledDateTime = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(result.ScheduledDateTime, user.UTCOffsetMinutes)) ?? String.Empty;
			}
			return result;
		}
	}
}
