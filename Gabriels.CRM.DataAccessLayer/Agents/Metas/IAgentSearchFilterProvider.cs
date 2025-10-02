using System.Collections.Generic;
using Gabriels.CRM.Common.Entities.Enums;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Agents.Search
{
	interface IAgentSearchFilterProvider
	{
		QueryContainer GetAccountsHierarchyFilter(string[] accountsHierarchy);

		QueryContainer GetIdAgentsFilter(string[] idAgents);

		QueryContainer GetKeywordFilter(string keyword, string searchInterface);

		QueryContainer GetMlsOfficeFilterQuery(string mlsOfficeIds);
	}
}
