using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.MassEmail;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.MassEmail;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.MassEmail;

namespace Gabriels.CRM.DataAccessLayer.MassEmail
{
	class MassEmailDAL : BaseDataAccessLayer, IMassEmailDAL
	{
		public MassEmailDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<MassEmailStatsInfo>> GetMassEmailStatsAsync(int idCampaign)
		{
			return await QueryAsync<MassEmailStatsInfo>("usp_CRM_GetMassEmailStats", new { IdCampaign = idCampaign });
		}
		public async Task<IEnumerable<MassEmailClickThroughUrlStatsInfo>> GetMassEmailClickThroughUrlStatsAsync(int idCampaign)
		{
			return await QueryAsync<MassEmailClickThroughUrlStatsInfo>("usp_CRM_GetMassEmailClickThroughUrlStats", new {IdCampaign = idCampaign});
		}
		public async Task<Tuple<IEnumerable<MassEmailContactStatsInfo>, int>> GetMassEmailContactStatsAsync(int idCampaign, int idAppUser, string clickThroughUrl, int? validationStatus, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending)
		{
	
			var result = await QueryMultipleAsync<MassEmailContactStatsInfo, int> ("usp_CRM_MassEmailContactStats", new
			{
				IdCampaign=idCampaign,
				IdAppUser = idAppUser,
				ClickThroughUrl = clickThroughUrl,
				ValidationStatus = validationStatus,
				RecordsFrom = recordsFrom, 
				RecordsTo = recordsTo,
				OrderBy  = orderBy, 
				OrderAscending = orderAscending
			});

			return new Tuple<IEnumerable<MassEmailContactStatsInfo>, int>(result.Item1, result.Item2.FirstOrDefault());
		}
		
	}
}
