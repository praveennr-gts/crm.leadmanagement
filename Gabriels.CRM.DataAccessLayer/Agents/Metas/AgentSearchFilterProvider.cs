using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Agents.Search;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Nest;
using System;

namespace Gabriels.CRM.DataAccessLayer.Agents.Metas
{
	class AgentSearchFilterProvider : IAgentSearchFilterProvider
	{
		private readonly IListingsFieldSuffixProvider _fieldSuffixProvider;

		public AgentSearchFilterProvider(IListingsFieldSuffixProvider fieldSuffixProvider)
		{
			_fieldSuffixProvider = fieldSuffixProvider;
		}

		public QueryContainer GetAccountsHierarchyFilter(string[] accountsHierarchy)
		{
			if (accountsHierarchy == null || accountsHierarchy.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<AgentESInfo>().Terms(term => term.Field(field => field.Account).Terms(accountsHierarchy));
		}

		public QueryContainer GetIdAgentsFilter(string[] idAgents)
		{
			if (idAgents == null || idAgents.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<AgentESInfo>().Terms(term => term.Field(field => field._Id).Terms(idAgents));
		}

		public QueryContainer GetKeywordFilter(string keyword, string searchInterface)
		{
			if (string.IsNullOrEmpty(keyword))
			{
				return null;
			}

			var wildCardKeyword = "*" + keyword.ToLowerInvariant() + "*";

			var queryAddress = new QueryContainerDescriptor<AgentESInfo>().Wildcard(field => field.Addresses.First().Full.Suffix(_fieldSuffixProvider.Language), wildCardKeyword);
			var queryIdAgent = GetIdAgentsFilter(keyword.Split(',').Select(k => k.Trim()).ToArray());
			var queryName = new QueryContainerDescriptor<AgentESInfo>().Wildcard(term => term.Field(field => field.Meta.Name).Value(wildCardKeyword))
						|| new QueryContainerDescriptor<AgentESInfo>().Wildcard(term => term.Field(field => field.Meta.LastName).Value(wildCardKeyword));
			var queryIdKey = new QueryContainerDescriptor<AgentESInfo>().Wildcard(term => term.Field(field => field.Id).Value(wildCardKeyword))
						|| new QueryContainerDescriptor<AgentESInfo>().Wildcard(term => term.Field(field => field.Meta.ForeignKey).Value(wildCardKeyword));
			var queryKeyword = new QueryContainerDescriptor<AgentESInfo>().Wildcard(field => field.Addresses.First().StreetDisplay.Suffix(_fieldSuffixProvider.Language), wildCardKeyword)
						|| new QueryContainerDescriptor<AgentESInfo>().Wildcard(field => field.Advertiser.Name, wildCardKeyword)
						|| new QueryContainerDescriptor<AgentESInfo>().Wildcard(field => field.Description.Details.Full.Suffix(_fieldSuffixProvider.Language), wildCardKeyword);

			switch (searchInterface)
			{
				case "address":
					return queryAddress;
				case "idagent":
					return queryIdAgent;
				case "keyword":
					return queryKeyword || queryName;
				case "idName":
					return queryIdKey || queryName;
				default:
					return queryAddress || queryIdAgent || queryKeyword;
			}
		}

		public QueryContainer GetMlsOfficeFilterQuery(string mlsOfficeIds)
		{
			if (string.IsNullOrEmpty(mlsOfficeIds))
			{
				return null;
			}

			var ids = mlsOfficeIds
				.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(id => id.Trim())
				.ToArray();

			return new QueryContainerDescriptor<AgentESInfo>()
				.Terms(t => t
					.Field(field => field.Meta.MlsOfficeId)
					.Terms(ids));
		}
	}
}
