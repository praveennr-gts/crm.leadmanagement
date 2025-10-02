using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Agents;
using Gabriels.CRM.Common.Logging;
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

		public async Task<Tuple<IEnumerable<AgentES>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null)
		{
			var rawAgentList = await _agentsDAL.GetRecordsByIdsAsync(accountHierarchy, ids, fields);

			return new Tuple<IEnumerable<AgentES>, int>(Mapper.Map<IEnumerable<AgentES>>(rawAgentList.Item1), rawAgentList.Item2);
		}

		public async Task<Tuple<IEnumerable<AgentES>, int>> GetRecordsByKeywordsAsync(string accountHierarchy, string sTerm, string[] fields = null)
		{
			try
			{
				var rawAgentList = await _agentsDAL.GetRecordsByKeywordsAsync(accountHierarchy, sTerm, fields);

				return new Tuple<IEnumerable<AgentES>, int>(Mapper.Map<IEnumerable<AgentES>>(rawAgentList.Item1), rawAgentList.Item2);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
