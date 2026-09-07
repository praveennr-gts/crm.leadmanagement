using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.DAL
{
	public class ActiveUsersDAL : BaseDataAccessLayer, IActiveUsersDAL
	{
		public ActiveUsersDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<ActiveAppUserInfo>> GetActiveAgentsAndBrokersAsync()
			=> await QueryAsync<ActiveAppUserInfo>("usp_GetActiveAgentsAndBrokers", null);
	}
}
