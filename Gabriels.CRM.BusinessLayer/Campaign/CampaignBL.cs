using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Campaign;

namespace Gabriels.CRM.BusinessLayer.Campaign
{
	public class CampaignBL : BaseBL, ICampaignBL
	{
		private readonly ICampaignDAL _campaignDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public CampaignBL(ICampaignDAL campaignDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_campaignDAL = campaignDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<bool> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			
			var convertToServerTimeZone = _timeZoneBL.ConvertToServerTimeZone(scheduledDateTime, user.UTCOffsetMinutes);

			return convertToServerTimeZone != null && await _campaignDAL.UpdateCampaignScheduledDateTimeAsync(idCampaign, (DateTime)convertToServerTimeZone, _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext) > 0;
		}
	}
}
