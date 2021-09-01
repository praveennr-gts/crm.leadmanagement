using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Teams;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Teams;

namespace Gabriels.CRM.BusinessLayer.Teams
{
	public class TeamsBL : BaseBL, ITeamsBL
	{
		private readonly ITeamsDAL _teamsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public TeamsBL(ITeamsDAL teamsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_teamsDAL = teamsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public TeamsBL(ITeamsDAL teamsDAL)
		{
			_teamsDAL = teamsDAL;
		}

		public async Task<Tuple<IEnumerable<Team>, int>> GetTeamsAsync(int recordsFrom = 0, int recordsTo = 50, string searchTerm = null, string orderBy = "Name", bool orderAscending = true)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _teamsDAL.GetTeamsAsync(user.CurrentContext.IdAppUserContext, recordsFrom, recordsTo, searchTerm, orderBy, orderAscending);

			var teams = Mapper.Map<IEnumerable<Team>>(result.Item1);

			return new Tuple<IEnumerable<Team>, int>(teams, result.Item2);
		}

		public async Task<IEnumerable<Agent>> GetTeamAgentsByTeamIdAsync(string idTeam)
		{
			var result = await _teamsDAL.GetTeamAgentsByTeamIdAsync(idTeam);
			return Mapper.Map<IEnumerable<Agent>>(result);
		}
	}
}
