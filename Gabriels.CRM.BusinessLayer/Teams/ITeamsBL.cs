using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Teams;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Teams
{
	[Intercept(InterceptorService.Security)]
	public interface ITeamsBL
	{
		Task<Tuple<IEnumerable<Team>, int>> GetTeamsAsync(int recordsFrom = 0, int recordsTo = 50, string searchTerm = null, string orderBy = "Name", bool orderAscending = true);
		Task<IEnumerable<Agent>> GetTeamAgentsByTeamIdAsync(string idTeam);
	}
}
