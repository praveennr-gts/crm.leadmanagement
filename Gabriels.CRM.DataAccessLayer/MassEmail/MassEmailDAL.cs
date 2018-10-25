using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.MassEmail;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.MassEmail;

namespace Gabriels.CRM.DataAccessLayer.MassEmail
{
	class MassEmailDAL : BaseDataAccessLayer, IMassEmailDAL
	{
		public MassEmailDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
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
		public async Task<Tuple<IEnumerable<MassEmailContactStatsInfo>, long>> GetMassEmailContactStatsAsync(int idCampaign, int idAppUser, string clickThroughUrl, int? validationStatus, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending)
		{
	
			var result = await QueryMultipleAsync<dynamic, long> ("usp_CRM_MassEmailContactStats", new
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

			var contacts = Slapper.AutoMapper.MapDynamic<MassEmailContactStatsInfo>(result.Item1);
			return new Tuple<IEnumerable<MassEmailContactStatsInfo>, long>(contacts, result.Item2.FirstOrDefault());

		}

	}
}
