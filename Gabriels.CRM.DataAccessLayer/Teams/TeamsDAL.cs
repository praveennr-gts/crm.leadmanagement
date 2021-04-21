using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Teams;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Teams;

namespace Gabriels.CRM.DataAccessLayer.Teams
{
	class TeamsDAL : BaseDataAccessLayer, ITeamsDAL
	{
		public TeamsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<Tuple<IEnumerable<TeamInfo>, int>> GetTeamsAsync(int idAppUserContext, int recordsFrom, int recordsTo, string searchTerm, string orderBy, bool orderAscending)
		{
			var result = await QueryMultipleAsync<dynamic, int>("usp_CRM_GetAgentTeams", new
			{
				IdAppUserContext = idAppUserContext,
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo,
				SearchTerm = searchTerm,
				OrderBy = orderBy,
				OrderAscending = orderAscending
			});

			var teams = Slapper.AutoMapper.MapDynamic<TeamInfo>(result.Item1);
			return new Tuple<IEnumerable<TeamInfo>, int>(teams, result.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<AgentInfo>> GetTeamAgentsByTeamIdAsync(string idTeam)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsByIdTeam", new
			{
				IdTeam = idTeam
			});
		}
	}
}
