using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Agents;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Agents
{
	[Intercept(InterceptorService.Security)]
	public interface IAgentsBL
	{
		Task<Tuple<IEnumerable<AgentES>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null);

		Task<Tuple<IEnumerable<AgentES>, int>> GetRecordsByKeywordsAsync(string accountHierarchy, string sTerm, string[] fields = null);
	}
}
