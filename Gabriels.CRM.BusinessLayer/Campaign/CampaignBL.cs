using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Campaign;

namespace Gabriels.CRM.BusinessLayer.Campaign
{
	public class CampaignBL : BaseBL, ICampaignBL
	{
		private readonly ICampaignDAL _campaignDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public CampaignBL(ICampaignDAL campaignDAL, IApplicationUserProvider applicationUserProvider)
		{
			_campaignDAL = campaignDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime)
		{
			return await _campaignDAL.UpdateCampaignScheduledDateTimeAsync(idCampaign, scheduledDateTime, _applicationUserProvider.GetApplicationUser().Token) > 0;
		}
	}
}
