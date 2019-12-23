using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Agents;
using Gabriels.CRM.DataAccessLayerContracts.Agents;

namespace Gabriels.CRM.BusinessLayer.Agents
{
	
	public class AgentsBL : BaseBL, IAgentsBL
	{
		private readonly IAgentsDAL _agentsDAL;

		public AgentsBL(IAgentsDAL agentsDAL)
		{
			_agentsDAL = agentsDAL;
		}

		public async Task<Tuple<IEnumerable<AgentES>, int>> GeRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null)
		{
			var rawAgentList = await _agentsDAL.GetRecordsByIdsAsync(accountHierarchy, ids, fields: fields);

			return new Tuple<IEnumerable<AgentES>, int>(Mapper.Map<IEnumerable<AgentES>>(rawAgentList.Item1), rawAgentList.Item2);
		}
	}
}
