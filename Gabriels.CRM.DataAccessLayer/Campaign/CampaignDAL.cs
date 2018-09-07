using System;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Campaign;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Campaign
{
	class CampaignDAL : BaseDataAccessLayer, ICampaignDAL
	{
		public CampaignDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<int> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime, string authenticationToken)
		{
			return await ExecuteAsync("usp_CRM_UpdateApplicationUserInfoContext", new { IdCampaign = idCampaign, ScheduledDateTime = scheduledDateTime, AuthenticationToken = authenticationToken });
		}
	}
}
