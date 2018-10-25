using System;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Campaign;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Campaign
{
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
	}
}
