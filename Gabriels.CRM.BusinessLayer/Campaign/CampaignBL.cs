using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Campaigns;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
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
											listingSearchCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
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

	}
}
