using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Agents;
using Gabriels.CRM.DataAccessLayerContracts.Agents;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Agents
{

	public class AgentsBL : BaseBL, IAgentsBL
	{
		private readonly IAgentsDAL _agentsDAL;

		public AgentsBL(IAgentsDAL agentsDAL)
		{
			_agentsDAL = agentsDAL;
		}

		public async Task<Tuple<IEnumerable<AgentES>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null)
		{
			var result = await _agentsDAL.GetRecordsByIdsAsync(accountHierarchy, ids, fields);

			return new Tuple<IEnumerable<AgentES>, int>(Mapper.Map<IEnumerable<AgentES>>(result.Agents), result.Total);
		}

		public async Task<Tuple<IEnumerable<AgentES>, int>> GetRecordsByKeywordsAsync(string accountHierarchy, string sTerm, string[] fields = null)
		{
			var result = await _agentsDAL.GetRecordsByKeywordsAsync(accountHierarchy, sTerm, fields);

			return new Tuple<IEnumerable<AgentES>, int>(Mapper.Map<IEnumerable<AgentES>>(result.Agents), result.Total);
		}
	}
}
