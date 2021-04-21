using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Teams;

namespace Gabriels.CRM.DataAccessLayerContracts.Teams
{
	[Intercept(InterceptorService.Security)]
	public interface ITeamsDAL
	{
		Task<Tuple<IEnumerable<TeamInfo>, int>> GetTeamsAsync(int idAppUserContext, int recordsFrom, int recordsTo, string searchTerm, string orderBy, bool orderAscending);
		Task<IEnumerable<AgentInfo>> GetTeamAgentsByTeamIdAsync(string idTeam);
	}
}
