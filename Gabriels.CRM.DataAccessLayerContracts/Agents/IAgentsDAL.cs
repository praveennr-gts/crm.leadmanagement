using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;

namespace Gabriels.CRM.DataAccessLayerContracts.Agents
{
	[Intercept(InterceptorService.Security)]
	public interface IAgentsDAL
	{
		Task<(IEnumerable<AgentESInfo> Agents, int Total)> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields);

		Task<(IEnumerable<AgentESInfo> Agents, int Total)> GetRecordsByKeywordsAsync(string accountHierarchy, string sTerm, string[] fields);
	}
}
