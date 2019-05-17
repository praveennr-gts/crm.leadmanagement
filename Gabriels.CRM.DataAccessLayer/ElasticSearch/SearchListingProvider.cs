using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Record;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.ElasticSearch
{
	class SearchListingProvider : ISearchFilterProvider
	{
		public SearchListingProvider()
		{ }

		public QueryContainer GetAccountFilter(int idAccountGroup, int idClient, int? idAccount) 
		{
			if (!idAccount.HasValue)
			{
				return null;
			}

			var accountFilter = string.Format("{0}{1}{2}",
				idAccountGroup > 0 ? idAccountGroup.ToString() : string.Empty,
				idClient > 0 ? "/" + idClient : string.Empty,
				idAccount.HasValue ? "/" + idAccount.Value : string.Empty);

			if (string.IsNullOrEmpty(accountFilter))
			{
				return null;
			}

			return new QueryContainerDescriptor<RawRecord>().Terms(term => term.Field(field => field.Account).Terms(accountFilter));
		}

		public QueryContainer GetIdAgentFilter(string idAgent)
		{
			if (string.IsNullOrEmpty(idAgent))
			{
				return null;
			}

			return new QueryContainerDescriptor<RawSalesRecord>().Terms(term => term.Field(field => field.Agents.Select(a => a.Id)).Terms(idAgent));
		}

		public QueryContainer GetShowOnlyBrokersFilter(string idBrokerPartial)
		{
			if (string.IsNullOrEmpty(idBrokerPartial))
			{
				return null;
			}

			return new QueryContainerDescriptor<RawSalesRecord>().Wildcard(rec => rec.Broker.Id, idBrokerPartial);
		}
	}
}
